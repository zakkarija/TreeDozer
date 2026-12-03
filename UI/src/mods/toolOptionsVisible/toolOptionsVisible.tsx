import { ModuleRegistryExtend } from "cs2/modding";
import { tool } from "cs2/bindings";

export const ToolOptionsVisibility: ModuleRegistryExtend = (useToolOptionsVisible: any) => {
    return (...args: any[]) => useToolOptionsVisible(...args) || tool.activeTool$.value.id == tool.BULLDOZE_TOOL;
}
