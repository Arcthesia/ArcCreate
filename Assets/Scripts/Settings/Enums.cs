namespace ArcCreate
{
    public enum EarlyLateTextPosition
    {
        Middle = 0,
        Top = 1,
        Bottom = 2,
    }

    public enum FrPmPosition
    {
        Middle = 0,
        InfoPanel = 1,
        Off = 2,
    }

    public enum InputMode
    {
        Auto = 0,
        AutoController = 1,
        Touch = 2,
        Controller = 3,
        Mouse = 4,
        Idle = 5,
    }

    public enum ForceUIThemeMode
    {
        Default = 0,
        Light = 1,
        Dark = 2,
    }

    public enum ScoreDisplayMode
    {
        Default = 0,
        Predictive = 1,
        Difference = 2,
        Decrease = 3,
    }

    public enum PauseButtonMode
    {
        ClickOnce = 0,
        DoubleClick = 1,
        Hold = 2,
        Disable = 3,
    }
    
    public enum TimelineMode
    {
        Point = 0,
        Drag = 1
    }
}