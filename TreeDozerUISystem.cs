using Colossal.UI.Binding;
using Game.Tools;
using Game.UI;
using Unity.Mathematics;

namespace TreeDozer
{
    /// <summary>
    /// Exposes the brush state to the UI module, which adds a section to the bulldozer's tool options panel.
    /// </summary>
    public partial class TreeDozerUISystem : UISystemBase
    {
        // Must match "id" in UI/mod.json.
        public const string kGroup = "TreeDozer";

        private ToolSystem m_ToolSystem;
        private TreeDozerTool m_TreeDozerTool;
        private ValueBinding<bool> m_BrushActive;
        private ValueBinding<float> m_BrushRadius;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_ToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_TreeDozerTool = World.GetOrCreateSystemManaged<TreeDozerTool>();

            AddBinding(m_BrushActive = new ValueBinding<bool>(kGroup, "BrushActive", false));
            AddBinding(m_BrushRadius = new ValueBinding<float>(kGroup, "BrushRadius", Mod.Settings.BrushRadius));
            AddBinding(new TriggerBinding(kGroup, "ToggleBrush", () => m_TreeDozerTool.Toggle(returnToBulldozer: true)));
            AddBinding(new TriggerBinding(kGroup, "GrowBrush", () => m_TreeDozerTool.ChangeRadius(TreeDozerTool.kRadiusStep)));
            AddBinding(new TriggerBinding(kGroup, "ShrinkBrush", () => m_TreeDozerTool.ChangeRadius(-TreeDozerTool.kRadiusStep)));
        }

        protected override void OnUpdate()
        {
            m_BrushActive.Update(m_ToolSystem.activeTool == m_TreeDozerTool);
            m_BrushRadius.Update(math.round(Mod.Settings.BrushRadius));
        }
    }
}
