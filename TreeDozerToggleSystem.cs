using Game;
using Game.Input;

namespace TreeDozer
{
    /// <summary>
    /// Listens for the toggle key binding and switches the TreeDozer brush on or off.
    /// </summary>
    public partial class TreeDozerToggleSystem : GameSystemBase
    {
        private TreeDozerTool m_TreeDozerTool;
        private ProxyAction m_ToggleAction;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_TreeDozerTool = World.GetOrCreateSystemManaged<TreeDozerTool>();
            m_ToggleAction = Mod.Settings.GetAction(Setting.kToggleToolActionName);
            m_ToggleAction.shouldBeEnabled = true;
        }

        protected override void OnUpdate()
        {
            if (m_ToggleAction.WasPerformedThisFrame())
            {
                m_TreeDozerTool.Toggle();
            }
        }
    }
}
