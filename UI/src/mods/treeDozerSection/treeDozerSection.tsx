import { ModuleRegistryExtend } from "cs2/modding";
import { bindValue, trigger, useValue } from "cs2/api";
import { tool } from "cs2/bindings";
import { VanillaComponentResolver } from "mods/VanillaComponentResolver/VanillaComponentResolver";
import mod from "mod.json";
import treeSrc from "images/treedozer-tree.svg";
import arrowUpSrc from "images/treedozer-arrow-up.svg";
import arrowDownSrc from "images/treedozer-arrow-down.svg";

// Bindings defined in TreeDozerUISystem.cs.
const brushActive$ = bindValue<boolean>(mod.id, "BrushActive");
const brushRadius$ = bindValue<number>(mod.id, "BrushRadius");

function descriptionTooltip(title: string, description: string): JSX.Element {
    const theme = VanillaComponentResolver.instance.descriptionTooltipTheme;
    return (
        <>
            <div className={theme.title}>{title}</div>
            <div className={theme.content}>{description}</div>
        </>
    );
}

export const TreeDozerSection: ModuleRegistryExtend = (Component: any) => {
    return (props) => {
        const brushActive = useValue(brushActive$);
        const brushRadius = useValue(brushRadius$);
        // The brush shares the bulldozer's tool id, so this is true for both.
        const bulldozeToolActive = useValue(tool.activeTool$).id == tool.BULLDOZE_TOOL;

        const result: JSX.Element = Component(props);
        if (!bulldozeToolActive) {
            return result;
        }

        const vcr = VanillaComponentResolver.instance;
        result.props.children?.push(
            <>
                {brushActive && (
                    <vcr.Section title="Brush Size">
                        <vcr.ToolButton
                            className={vcr.mouseToolOptionsTheme.startButton}
                            tooltip="Shrink brush"
                            onSelect={() => trigger(mod.id, "ShrinkBrush")}
                            src={arrowDownSrc}
                            focusKey={vcr.FOCUS_DISABLED}
                        />
                        <div className={vcr.mouseToolOptionsTheme.numberField}>{brushRadius + " m"}</div>
                        <vcr.ToolButton
                            className={vcr.mouseToolOptionsTheme.endButton}
                            tooltip="Grow brush"
                            onSelect={() => trigger(mod.id, "GrowBrush")}
                            src={arrowUpSrc}
                            focusKey={vcr.FOCUS_DISABLED}
                        />
                    </vcr.Section>
                )}
                <vcr.Section title="TreeDozer">
                    <vcr.ToolButton
                        className={vcr.toolButtonTheme.button}
                        selected={brushActive}
                        tooltip={descriptionTooltip("TreeDozer", "Hold left click to remove every tree under the brush, of any type. Trees that belong to buildings are left alone unless enabled in the mod options.")}
                        onSelect={() => trigger(mod.id, "ToggleBrush")}
                        src={treeSrc}
                        focusKey={vcr.FOCUS_DISABLED}
                    />
                </vcr.Section>
            </>
        );
        return result;
    };
}
