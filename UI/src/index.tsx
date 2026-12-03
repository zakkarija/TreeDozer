import { ModRegistrar } from "cs2/modding";
import { VanillaComponentResolver } from "mods/VanillaComponentResolver/VanillaComponentResolver";
import { TreeDozerSection } from "mods/treeDozerSection/treeDozerSection";
import { ToolOptionsVisibility } from "mods/toolOptionsVisible/toolOptionsVisible";

const register: ModRegistrar = (moduleRegistry) => {
    VanillaComponentResolver.setRegistry(moduleRegistry);

    // Adds the TreeDozer section to the bulldozer's tool options panel.
    moduleRegistry.extend("game-ui/game/components/tool-options/mouse-tool-options/mouse-tool-options.tsx", "MouseToolOptions", TreeDozerSection);

    // The vanilla bulldozer has no tool options panel, so make sure it is shown.
    moduleRegistry.extend("game-ui/game/components/tool-options/tool-options-panel.tsx", "useToolOptionsVisible", ToolOptionsVisibility);
}

export default register;
