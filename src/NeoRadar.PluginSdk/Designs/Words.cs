namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents the anchor edge words a design writes.
/// </summary>
public enum AnchorEdge
{
    Left,
    Right,
    Top,
    Bottom,
    Baseline,
}

/// <summary>
/// Represents the bevel join words a design writes.
/// </summary>
/// <remarks>Which colour takes the top-right and bottom-left corners.</remarks>
public enum BevelJoin
{
    LightLast,
    DarkLast,
}

/// <summary>
/// Represents the bevel style words a design writes.
/// </summary>
/// <remarks>Raised lights the top and left; Sunken darkens them.</remarks>
public enum BevelStyle
{
    Raised,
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
    Solid,
    Dash,
}

/// <summary>
/// Represents the box layout words a design writes.
/// </summary>
public enum BoxLayout
{
    Row,
    Column,
    Grid,
    Layers,
    Dock,
    Free,
    Wrap,
}

/// <summary>
/// Represents the dock side words a design writes.
/// </summary>
/// <remarks>The edge a part takes in a dock layout; Fill parts share what is left.</remarks>
public enum DockSide
{
    Top,
    Bottom,
    Left,
    Right,
    Fill,
}

/// <summary>
/// Represents the edge smoothing words a design writes.
/// </summary>
public enum EdgeSmoothing
{
    Smooth,
    Crisp,
}

/// <summary>
/// Represents the frame backdrop words a design writes.
/// </summary>
public enum FrameBackdrop
{
    Opaque,
    Transparent,
    Blur,
}

/// <summary>
/// Represents the frame chrome words a design writes.
/// </summary>
public enum FrameChrome
{
    Designed,
    Native,
}

/// <summary>
/// Represents the frame close on words a design writes.
/// </summary>
public enum FrameCloseOn
{
    Never,
    Deactivate,
    Escape,
    Both,
}

/// <summary>
/// Represents the frame edge words a design writes.
/// </summary>
public enum FrameEdge
{
    Top,
    Bottom,
    Left,
    Right,
}

/// <summary>
/// Represents the frame kind words a design writes.
/// </summary>
public enum FrameKind
{
    Window,
    Float,
    Dock,
    InRadar,
    Popup,
}

/// <summary>
/// Represents the frame layer words a design writes.
/// </summary>
/// <remarks>The client's stacking bands.</remarks>
public enum FrameLayer
{
    Tool,
    Inset,
    Pinned,
}

/// <summary>
/// Represents the frame open words a design writes.
/// </summary>
/// <remarks>Start opens the pane with its profile.</remarks>
public enum FrameOpen
{
    Start,
    OnAction,
}

/// <summary>
/// Represents the frame resize words a design writes.
/// </summary>
public enum FrameResize
{
    None,
    Horizontal,
    Vertical,
    Both,
}

/// <summary>
/// Represents the gradient kind words a design writes.
/// </summary>
public enum GradientKind
{
    Linear,
    Radial,
}

/// <summary>
/// Represents the image fit words a design writes.
/// </summary>
/// <remarks>How an image block's image fits its part.</remarks>
public enum ImageFit
{
    None,
    Contain,
    Cover,
    Stretch,
}

/// <summary>
/// Represents the image sampling words a design writes.
/// </summary>
public enum ImageSampling
{
    Nearest,
    Smooth,
}

/// <summary>
/// Represents the input commit words a design writes.
/// </summary>
/// <remarks>Action: only a pane action of the contract commits.</remarks>
public enum InputCommit
{
    Enter,
    EnterOrBlur,
    Action,
}

/// <summary>
/// Represents the input part words a design writes.
/// </summary>
/// <remarks>What a child of an input draws.</remarks>
public enum InputPart
{
    Caret,
    Selection,
    Placeholder,
}

/// <summary>
/// Represents the paint image fit words a design writes.
/// </summary>
/// <remarks>How an image fills a part it paints.</remarks>
public enum PaintImageFit
{
    None,
    Contain,
    Cover,
    Stretch,
    Tile,
}

/// <summary>
/// Represents the part align words a design writes.
/// </summary>
/// <remarks>Where a part sits across its parent's cell.</remarks>
public enum PartAlign
{
    Start,
    Centre,
    End,
    Fill,
}

/// <summary>
/// Represents the part cursor words a design writes.
/// </summary>
public enum PartCursor
{
    Arrow,
    Hand,
    Text,
    Move,
    ResizeH,
    ResizeV,
    Cross,
    None,
}

/// <summary>
/// Represents the repeat direction words a design writes.
/// </summary>
public enum RepeatDirection
{
    Column,
    Row,
    Wrap,
}

/// <summary>
/// Represents the screen corner words a design writes.
/// </summary>
public enum ScreenCorner
{
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight,
}

/// <summary>
/// Represents the scroll axis words a design writes.
/// </summary>
public enum ScrollAxis
{
    Vertical,
    Horizontal,
    Both,
}

/// <summary>
/// Represents the shape figure words a design writes.
/// </summary>
public enum ShapeFigure
{
    Line,
    Rect,
    Ellipse,
    Polygon,
    Path,
}

/// <summary>
/// Represents the stroke cap words a design writes.
/// </summary>
public enum StrokeCap
{
    Flat,
    Round,
    Square,
}

/// <summary>
/// Represents the stroke join words a design writes.
/// </summary>
public enum StrokeJoin
{
    Mitre,
    Round,
    Bevel,
}

/// <summary>
/// Represents the text align words a design writes.
/// </summary>
public enum TextAlign
{
    Start,
    Centre,
    End,
}

/// <summary>
/// Represents the text align by words a design writes.
/// </summary>
/// <remarks>What places a run up and down its part.</remarks>
public enum TextAlignBy
{
    Box,
    Ink,
    Baseline,
}

/// <summary>
/// Represents the text case words a design writes.
/// </summary>
public enum TextCase
{
    AsWritten,
    Upper,
    Lower,
}

/// <summary>
/// Represents the text smoothing words a design writes.
/// </summary>
public enum TextSmoothing
{
    Platform,
    None,
    Grey,
    Subpixel,
}

/// <summary>
/// Represents the text snap words a design writes.
/// </summary>
/// <remarks>Whether a run's left edge is rounded to a device pixel.</remarks>
public enum TextSnap
{
    Pixel,
    None,
}

/// <summary>
/// Represents the text trim words a design writes.
/// </summary>
public enum TextTrim
{
    None,
    Clip,
    Ellipsis,
}

/// <summary>
/// Represents the text weight words a design writes.
/// </summary>
public enum TextWeight
{
    Thin,
    Light,
    Regular,
    Medium,
    Semibold,
    Bold,
    Extrabold,
}

/// <summary>
/// Represents the text wrap words a design writes.
/// </summary>
public enum TextWrap
{
    None,
    Word,
    Anywhere,
}
