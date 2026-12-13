namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents the anchor edge words a design writes.
/// </summary>
public enum AnchorEdge
{
    /// <summary>
    /// The "left" anchor edge.
    /// </summary>
    Left,

    /// <summary>
    /// The "right" anchor edge.
    /// </summary>
    Right,

    /// <summary>
    /// The "top" anchor edge.
    /// </summary>
    Top,

    /// <summary>
    /// The "bottom" anchor edge.
    /// </summary>
    Bottom,

    /// <summary>
    /// The "baseline" anchor edge.
    /// </summary>
    Baseline,
}

/// <summary>
/// Represents the bevel join words a design writes.
/// </summary>
/// <remarks>Which colour takes the top-right and bottom-left corners.</remarks>
public enum BevelJoin
{
    /// <summary>
    /// The "lightLast" bevel join.
    /// </summary>
    LightLast,

    /// <summary>
    /// The "darkLast" bevel join.
    /// </summary>
    DarkLast,
}

/// <summary>
/// Represents the bevel style words a design writes.
/// </summary>
/// <remarks>Raised lights the top and left; Sunken darkens them.</remarks>
public enum BevelStyle
{
    /// <summary>
    /// The "raised" bevel style.
    /// </summary>
    Raised,

    /// <summary>
    /// The "sunken" bevel style.
    /// </summary>
    Sunken,
}

/// <summary>
/// Represents the border join words a design writes.
/// </summary>
public enum BorderJoin
{
    /// <summary>Left and right run the full height, top and bottom between them. It has no word: it is the join when none is written.</summary>
    SidesRunFull,

    /// <summary>Each corner is cut on its diagonal.</summary>
    Mitre,
}

/// <summary>
/// Represents the border line words a design writes.
/// </summary>
public enum BorderLine
{
    /// <summary>
    /// The "solid" border line.
    /// </summary>
    Solid,

    /// <summary>
    /// The "dash" border line.
    /// </summary>
    Dash,
}

/// <summary>
/// Represents the box layout words a design writes.
/// </summary>
public enum BoxLayout
{
    /// <summary>
    /// The "row" box layout.
    /// </summary>
    Row,

    /// <summary>
    /// The "column" box layout.
    /// </summary>
    Column,

    /// <summary>
    /// The "grid" box layout.
    /// </summary>
    Grid,

    /// <summary>
    /// The "layers" box layout.
    /// </summary>
    Layers,

    /// <summary>
    /// The "dock" box layout.
    /// </summary>
    Dock,

    /// <summary>
    /// The "free" box layout.
    /// </summary>
    Free,

    /// <summary>
    /// The "wrap" box layout.
    /// </summary>
    Wrap,
}

/// <summary>
/// Represents the dock side words a design writes.
/// </summary>
/// <remarks>The edge a part takes in a dock layout; Fill parts share what is left.</remarks>
public enum DockSide
{
    /// <summary>
    /// The "top" dock side.
    /// </summary>
    Top,

    /// <summary>
    /// The "bottom" dock side.
    /// </summary>
    Bottom,

    /// <summary>
    /// The "left" dock side.
    /// </summary>
    Left,

    /// <summary>
    /// The "right" dock side.
    /// </summary>
    Right,

    /// <summary>
    /// The "fill" dock side.
    /// </summary>
    Fill,
}

/// <summary>
/// Represents the edge smoothing words a design writes.
/// </summary>
public enum EdgeSmoothing
{
    /// <summary>
    /// The "smooth" edge smoothing.
    /// </summary>
    Smooth,

    /// <summary>
    /// The "crisp" edge smoothing.
    /// </summary>
    Crisp,
}

/// <summary>
/// Represents the frame backdrop words a design writes.
/// </summary>
public enum FrameBackdrop
{
    /// <summary>
    /// The "opaque" frame backdrop.
    /// </summary>
    Opaque,

    /// <summary>
    /// The "transparent" frame backdrop.
    /// </summary>
    Transparent,

    /// <summary>
    /// The "blur" frame backdrop.
    /// </summary>
    Blur,
}

/// <summary>
/// Represents the frame chrome words a design writes.
/// </summary>
public enum FrameChrome
{
    /// <summary>
    /// The "designed" frame chrome.
    /// </summary>
    Designed,

    /// <summary>
    /// The "native" frame chrome.
    /// </summary>
    Native,
}

/// <summary>
/// Represents the frame close on words a design writes.
/// </summary>
public enum FrameCloseOn
{
    /// <summary>
    /// The "never" frame close on.
    /// </summary>
    Never,

    /// <summary>
    /// The "deactivate" frame close on.
    /// </summary>
    Deactivate,

    /// <summary>
    /// The "escape" frame close on.
    /// </summary>
    Escape,

    /// <summary>
    /// The "both" frame close on.
    /// </summary>
    Both,
}

/// <summary>
/// Represents the frame corner words a design writes.
/// </summary>
public enum FrameCorner
{
    /// <summary>
    /// The "across" frame corner.
    /// </summary>
    Across,

    /// <summary>
    /// The "sides" frame corner.
    /// </summary>
    Sides,
}

/// <summary>
/// Represents the frame edge words a design writes.
/// </summary>
public enum FrameEdge
{
    /// <summary>
    /// The "top" frame edge.
    /// </summary>
    Top,

    /// <summary>
    /// The "bottom" frame edge.
    /// </summary>
    Bottom,

    /// <summary>
    /// The "left" frame edge.
    /// </summary>
    Left,

    /// <summary>
    /// The "right" frame edge.
    /// </summary>
    Right,
}

/// <summary>
/// Represents the frame kind words a design writes.
/// </summary>
public enum FrameKind
{
    /// <summary>
    /// The "window" frame kind.
    /// </summary>
    Window,

    /// <summary>
    /// The "float" frame kind.
    /// </summary>
    Float,

    /// <summary>
    /// The "dock" frame kind.
    /// </summary>
    Dock,

    /// <summary>
    /// The "inRadar" frame kind.
    /// </summary>
    InRadar,

    /// <summary>
    /// The "popup" frame kind.
    /// </summary>
    Popup,
}

/// <summary>
/// Represents the frame layer words a design writes.
/// </summary>
/// <remarks>The client's stacking bands.</remarks>
public enum FrameLayer
{
    /// <summary>
    /// The "tool" frame layer.
    /// </summary>
    Tool,

    /// <summary>
    /// The "inset" frame layer.
    /// </summary>
    Inset,

    /// <summary>
    /// The "pinned" frame layer.
    /// </summary>
    Pinned,
}

/// <summary>
/// Represents the frame open words a design writes.
/// </summary>
/// <remarks>Start opens the pane with its profile.</remarks>
public enum FrameOpen
{
    /// <summary>
    /// The "start" frame open.
    /// </summary>
    Start,

    /// <summary>
    /// The "onAction" frame open.
    /// </summary>
    OnAction,
}

/// <summary>
/// Represents the frame resize words a design writes.
/// </summary>
public enum FrameResize
{
    /// <summary>
    /// The "none" frame resize.
    /// </summary>
    None,

    /// <summary>
    /// The "horizontal" frame resize.
    /// </summary>
    Horizontal,

    /// <summary>
    /// The "vertical" frame resize.
    /// </summary>
    Vertical,

    /// <summary>
    /// The "both" frame resize.
    /// </summary>
    Both,
}

/// <summary>
/// Represents the gradient kind words a design writes.
/// </summary>
public enum GradientKind
{
    /// <summary>
    /// The "linear" gradient kind.
    /// </summary>
    Linear,

    /// <summary>
    /// The "radial" gradient kind.
    /// </summary>
    Radial,
}

/// <summary>
/// Represents the image fit words a design writes.
/// </summary>
/// <remarks>How an image block's image fits its part.</remarks>
public enum ImageFit
{
    /// <summary>
    /// The "none" image fit.
    /// </summary>
    None,

    /// <summary>
    /// The "contain" image fit.
    /// </summary>
    Contain,

    /// <summary>
    /// The "cover" image fit.
    /// </summary>
    Cover,

    /// <summary>
    /// The "stretch" image fit.
    /// </summary>
    Stretch,
}

/// <summary>
/// Represents the image sampling words a design writes.
/// </summary>
public enum ImageSampling
{
    /// <summary>
    /// The "nearest" image sampling.
    /// </summary>
    Nearest,

    /// <summary>
    /// The "smooth" image sampling.
    /// </summary>
    Smooth,
}

/// <summary>
/// Represents the input commit words a design writes.
/// </summary>
/// <remarks>Action: only a pane action of the contract commits.</remarks>
public enum InputCommit
{
    /// <summary>
    /// The "enter" input commit.
    /// </summary>
    Enter,

    /// <summary>
    /// The "enterOrBlur" input commit.
    /// </summary>
    EnterOrBlur,

    /// <summary>
    /// The "action" input commit.
    /// </summary>
    Action,
}

/// <summary>
/// Represents the input part words a design writes.
/// </summary>
/// <remarks>What a child of an input draws.</remarks>
public enum InputPart
{
    /// <summary>
    /// The "caret" input part.
    /// </summary>
    Caret,

    /// <summary>
    /// The "selection" input part.
    /// </summary>
    Selection,

    /// <summary>
    /// The "placeholder" input part.
    /// </summary>
    Placeholder,
}

/// <summary>
/// Represents the paint image fit words a design writes.
/// </summary>
/// <remarks>How an image fills a part it paints.</remarks>
public enum PaintImageFit
{
    /// <summary>
    /// The "none" paint image fit.
    /// </summary>
    None,

    /// <summary>
    /// The "contain" paint image fit.
    /// </summary>
    Contain,

    /// <summary>
    /// The "cover" paint image fit.
    /// </summary>
    Cover,

    /// <summary>
    /// The "stretch" paint image fit.
    /// </summary>
    Stretch,

    /// <summary>
    /// The "tile" paint image fit.
    /// </summary>
    Tile,
}

/// <summary>
/// Represents the part align words a design writes.
/// </summary>
/// <remarks>Where a part sits across its parent's cell.</remarks>
public enum PartAlign
{
    /// <summary>
    /// The "start" part align.
    /// </summary>
    Start,

    /// <summary>
    /// The "centre" part align.
    /// </summary>
    Centre,

    /// <summary>
    /// The "end" part align.
    /// </summary>
    End,

    /// <summary>
    /// The "fill" part align.
    /// </summary>
    Fill,
}

/// <summary>
/// Represents the part cursor words a design writes.
/// </summary>
public enum PartCursor
{
    /// <summary>
    /// The "arrow" part cursor.
    /// </summary>
    Arrow,

    /// <summary>
    /// The "hand" part cursor.
    /// </summary>
    Hand,

    /// <summary>
    /// The "text" part cursor.
    /// </summary>
    Text,

    /// <summary>
    /// The "move" part cursor.
    /// </summary>
    Move,

    /// <summary>
    /// The "resizeH" part cursor.
    /// </summary>
    ResizeH,

    /// <summary>
    /// The "resizeV" part cursor.
    /// </summary>
    ResizeV,

    /// <summary>
    /// The "cross" part cursor.
    /// </summary>
    Cross,

    /// <summary>
    /// The "none" part cursor.
    /// </summary>
    None,
}

/// <summary>
/// Represents the repeat direction words a design writes.
/// </summary>
public enum RepeatDirection
{
    /// <summary>
    /// The "column" repeat direction.
    /// </summary>
    Column,

    /// <summary>
    /// The "row" repeat direction.
    /// </summary>
    Row,

    /// <summary>
    /// The "wrap" repeat direction.
    /// </summary>
    Wrap,
}

/// <summary>
/// Represents the screen corner words a design writes.
/// </summary>
public enum ScreenCorner
{
    /// <summary>
    /// The "topLeft" screen corner.
    /// </summary>
    TopLeft,

    /// <summary>
    /// The "topRight" screen corner.
    /// </summary>
    TopRight,

    /// <summary>
    /// The "bottomLeft" screen corner.
    /// </summary>
    BottomLeft,

    /// <summary>
    /// The "bottomRight" screen corner.
    /// </summary>
    BottomRight,
}

/// <summary>
/// Represents the scroll axis words a design writes.
/// </summary>
public enum ScrollAxis
{
    /// <summary>
    /// The "vertical" scroll axis.
    /// </summary>
    Vertical,

    /// <summary>
    /// The "horizontal" scroll axis.
    /// </summary>
    Horizontal,

    /// <summary>
    /// The "both" scroll axis.
    /// </summary>
    Both,
}

/// <summary>
/// Represents the shape figure words a design writes.
/// </summary>
public enum ShapeFigure
{
    /// <summary>
    /// The "line" shape figure.
    /// </summary>
    Line,

    /// <summary>
    /// The "rect" shape figure.
    /// </summary>
    Rect,

    /// <summary>
    /// The "ellipse" shape figure.
    /// </summary>
    Ellipse,

    /// <summary>
    /// The "polygon" shape figure.
    /// </summary>
    Polygon,

    /// <summary>
    /// The "path" shape figure.
    /// </summary>
    Path,
}

/// <summary>
/// Represents the stroke cap words a design writes.
/// </summary>
public enum StrokeCap
{
    /// <summary>
    /// The "flat" stroke cap.
    /// </summary>
    Flat,

    /// <summary>
    /// The "round" stroke cap.
    /// </summary>
    Round,

    /// <summary>
    /// The "square" stroke cap.
    /// </summary>
    Square,
}

/// <summary>
/// Represents the stroke join words a design writes.
/// </summary>
public enum StrokeJoin
{
    /// <summary>
    /// The "mitre" stroke join.
    /// </summary>
    Mitre,

    /// <summary>
    /// The "round" stroke join.
    /// </summary>
    Round,

    /// <summary>
    /// The "bevel" stroke join.
    /// </summary>
    Bevel,
}

/// <summary>
/// Represents the text align words a design writes.
/// </summary>
public enum TextAlign
{
    /// <summary>
    /// The "start" text align.
    /// </summary>
    Start,

    /// <summary>
    /// The "centre" text align.
    /// </summary>
    Centre,

    /// <summary>
    /// The "end" text align.
    /// </summary>
    End,
}

/// <summary>
/// Represents the text align by words a design writes.
/// </summary>
/// <remarks>What places a run up and down its part.</remarks>
public enum TextAlignBy
{
    /// <summary>
    /// The "box" text align by.
    /// </summary>
    Box,

    /// <summary>
    /// The "ink" text align by.
    /// </summary>
    Ink,

    /// <summary>
    /// The "baseline" text align by.
    /// </summary>
    Baseline,
}

/// <summary>
/// Represents the text case words a design writes.
/// </summary>
public enum TextCase
{
    /// <summary>
    /// The "asWritten" text case.
    /// </summary>
    AsWritten,

    /// <summary>
    /// The "upper" text case.
    /// </summary>
    Upper,

    /// <summary>
    /// The "lower" text case.
    /// </summary>
    Lower,
}

/// <summary>
/// Represents the text smoothing words a design writes.
/// </summary>
public enum TextSmoothing
{
    /// <summary>
    /// The "platform" text smoothing.
    /// </summary>
    Platform,

    /// <summary>
    /// The "none" text smoothing.
    /// </summary>
    None,

    /// <summary>
    /// The "grey" text smoothing.
    /// </summary>
    Grey,

    /// <summary>
    /// The "subpixel" text smoothing.
    /// </summary>
    Subpixel,
}

/// <summary>
/// Represents the text snap words a design writes.
/// </summary>
/// <remarks>Whether a run's left edge is rounded to a device pixel.</remarks>
public enum TextSnap
{
    /// <summary>
    /// The "pixel" text snap.
    /// </summary>
    Pixel,

    /// <summary>
    /// The "none" text snap.
    /// </summary>
    None,
}

/// <summary>
/// Represents the text trim words a design writes.
/// </summary>
public enum TextTrim
{
    /// <summary>
    /// The "none" text trim.
    /// </summary>
    None,

    /// <summary>
    /// The "clip" text trim.
    /// </summary>
    Clip,

    /// <summary>
    /// The "ellipsis" text trim.
    /// </summary>
    Ellipsis,
}

/// <summary>
/// Represents the text weight words a design writes.
/// </summary>
public enum TextWeight
{
    /// <summary>
    /// The "thin" text weight.
    /// </summary>
    Thin,

    /// <summary>
    /// The "light" text weight.
    /// </summary>
    Light,

    /// <summary>
    /// The "regular" text weight.
    /// </summary>
    Regular,

    /// <summary>
    /// The "medium" text weight.
    /// </summary>
    Medium,

    /// <summary>
    /// The "semibold" text weight.
    /// </summary>
    Semibold,

    /// <summary>
    /// The "bold" text weight.
    /// </summary>
    Bold,

    /// <summary>
    /// The "extrabold" text weight.
    /// </summary>
    Extrabold,
}

/// <summary>
/// Represents the text wrap words a design writes.
/// </summary>
public enum TextWrap
{
    /// <summary>
    /// The "none" text wrap.
    /// </summary>
    None,

    /// <summary>
    /// The "word" text wrap.
    /// </summary>
    Word,

    /// <summary>
    /// The "anywhere" text wrap.
    /// </summary>
    Anywhere,
}

/// <summary>
/// Specifies what a menu does with an entry whose action is not offered now.
/// </summary>
public enum UnavailableRow
{
    /// <summary>
    /// The entry is left out of the menu.
    /// </summary>
    Hide,

    /// <summary>
    /// The entry is listed and cannot run, which a look reads as an <c>entryIsEnabled</c> of <c>0</c>.
    /// </summary>
    Disable,
}
