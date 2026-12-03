using Game.Common;
using Game.Input;
using Game.Prefabs;
using Game.Rendering;
using Game.Tools;
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;

namespace TreeDozer
{
    /// <summary>
    /// Circular brush that deletes every tree under it while the apply button is held, regardless of tree type.
    /// </summary>
    public partial class TreeDozerTool : ToolBaseSystem
    {
        public const float kRadiusStep = 5f;

        private OverlayRenderSystem m_OverlayRenderSystem;
        private ToolOutputBarrier m_ToolOutputBarrier;
        private BulldozeToolSystem m_BulldozeToolSystem;
        private EntityQuery m_FreeTreeQuery;
        private EntityQuery m_AllTreeQuery;
        private ProxyAction m_GrowAction;
        private ProxyAction m_ShrinkAction;

        // Shares the bulldozer's id and prefab so the game UI treats the brush as the bulldozer.
        public override string toolID => m_BulldozeToolSystem.toolID;

        public override PrefabBase GetPrefab()
        {
            return m_BulldozeToolSystem.GetPrefab();
        }

        public override bool TrySetPrefab(PrefabBase prefab)
        {
            return false;
        }

        public override void InitializeRaycast()
        {
            base.InitializeRaycast();
            m_ToolRaycastSystem.typeMask = TypeMask.Terrain;
        }

        /// <param name="returnToBulldozer">When turning off, go back to the bulldozer (used from its panel) instead of the default tool.</param>
        public void Toggle(bool returnToBulldozer = false)
        {
            if (m_ToolSystem.activeTool != this)
            {
                m_ToolSystem.activeTool = this;
            }
            else
            {
                m_ToolSystem.activeTool = returnToBulldozer ? m_BulldozeToolSystem : m_DefaultToolSystem;
            }
        }

        public void ChangeRadius(float delta)
        {
            Mod.Settings.BrushRadius = math.clamp(Mod.Settings.BrushRadius + delta, Setting.kMinRadius, Setting.kMaxRadius);
        }

        protected override void OnCreate()
        {
            Enabled = false;
            m_ToolOutputBarrier = World.GetOrCreateSystemManaged<ToolOutputBarrier>();
            m_OverlayRenderSystem = World.GetOrCreateSystemManaged<OverlayRenderSystem>();
            m_BulldozeToolSystem = World.GetOrCreateSystemManaged<BulldozeToolSystem>();
            base.OnCreate();

            m_FreeTreeQuery = SystemAPI.QueryBuilder()
                .WithAll<Game.Objects.Tree, Game.Objects.Transform>()
                .WithNone<Deleted, Temp, Owner>()
                .Build();

            m_AllTreeQuery = SystemAPI.QueryBuilder()
                .WithAll<Game.Objects.Tree, Game.Objects.Transform>()
                .WithNone<Deleted, Temp>()
                .Build();

            m_GrowAction = Mod.Settings.GetAction(Setting.kGrowBrushActionName);
            m_ShrinkAction = Mod.Settings.GetAction(Setting.kShrinkBrushActionName);
        }

        protected override void OnStartRunning()
        {
            base.OnStartRunning();
            applyAction.shouldBeEnabled = true;
            m_GrowAction.shouldBeEnabled = true;
            m_ShrinkAction.shouldBeEnabled = true;
            Mod.log.Info("TreeDozer brush enabled");
        }

        protected override void OnStopRunning()
        {
            base.OnStopRunning();
            applyAction.shouldBeEnabled = false;
            m_GrowAction.shouldBeEnabled = false;
            m_ShrinkAction.shouldBeEnabled = false;
            Mod.log.Info("TreeDozer brush disabled");
        }

        protected override JobHandle OnUpdate(JobHandle inputDeps)
        {
            Setting settings = Mod.Settings;
            if (m_GrowAction.WasPerformedThisFrame())
            {
                ChangeRadius(kRadiusStep);
            }

            if (m_ShrinkAction.WasPerformedThisFrame())
            {
                ChangeRadius(-kRadiusStep);
            }

            if (!GetRaycastResult(out Entity _, out RaycastHit hit))
            {
                return inputDeps;
            }

            float radius = math.max(settings.BrushRadius, Setting.kMinRadius);

            DrawBrushJob drawBrushJob = new DrawBrushJob
            {
                m_OverlayBuffer = m_OverlayRenderSystem.GetBuffer(out JobHandle overlayDeps),
                m_Position = hit.m_HitPosition,
                m_Radius = radius,
            };
            inputDeps = drawBrushJob.Schedule(JobHandle.CombineDependencies(inputDeps, overlayDeps));
            m_OverlayRenderSystem.AddBufferWriter(inputDeps);

            if (applyAction.IsPressed())
            {
                DeleteTreesInRadiusJob deleteJob = new DeleteTreesInRadiusJob
                {
                    m_EntityType = SystemAPI.GetEntityTypeHandle(),
                    m_TransformType = SystemAPI.GetComponentTypeHandle<Game.Objects.Transform>(isReadOnly: true),
                    m_Position = hit.m_HitPosition,
                    m_RadiusSq = radius * radius,
                    m_CommandBuffer = m_ToolOutputBarrier.CreateCommandBuffer().AsParallelWriter(),
                };
                EntityQuery query = settings.IncludeOwnedTrees ? m_AllTreeQuery : m_FreeTreeQuery;
                inputDeps = deleteJob.ScheduleParallel(query, inputDeps);
                m_ToolOutputBarrier.AddJobHandleForProducer(inputDeps);
            }

            return inputDeps;
        }

        [BurstCompile]
        private struct DeleteTreesInRadiusJob : IJobChunk
        {
            [ReadOnly]
            public EntityTypeHandle m_EntityType;
            [ReadOnly]
            public ComponentTypeHandle<Game.Objects.Transform> m_TransformType;
            public float3 m_Position;
            public float m_RadiusSq;
            public EntityCommandBuffer.ParallelWriter m_CommandBuffer;

            public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in v128 chunkEnabledMask)
            {
                NativeArray<Entity> entities = chunk.GetNativeArray(m_EntityType);
                NativeArray<Game.Objects.Transform> transforms = chunk.GetNativeArray(ref m_TransformType);
                for (int i = 0; i < chunk.Count; i++)
                {
                    // Horizontal distance only, so trees on slopes under the brush are still caught.
                    if (math.distancesq(transforms[i].m_Position.xz, m_Position.xz) <= m_RadiusSq)
                    {
                        m_CommandBuffer.AddComponent<Deleted>(unfilteredChunkIndex, entities[i]);
                    }
                }
            }
        }

        [BurstCompile]
        private struct DrawBrushJob : IJob
        {
            public OverlayRenderSystem.Buffer m_OverlayBuffer;
            public float3 m_Position;
            public float m_Radius;

            public void Execute()
            {
                m_OverlayBuffer.DrawCircle(new UnityEngine.Color(0.36f, 0.85f, 0.42f, 1f), default, m_Radius / 20f, 0, new float2(0, 1), m_Position, m_Radius * 2f);
            }
        }
    }
}
