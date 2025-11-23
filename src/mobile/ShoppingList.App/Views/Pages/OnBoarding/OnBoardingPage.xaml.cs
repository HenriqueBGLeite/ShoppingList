namespace ShoppingList.App.Views.Pages.OnBoarding;

public partial class OnBoardingPage : ContentPage
{
    private const uint ANIMATION_DURATION = 1500;
    private const uint ANIMATION_RATE = 20;

    public OnBoardingPage()
	{
		InitializeComponent();
        SizeChanged += OnSizeChanged;
	}

    private void OnSizeChanged(object? sender, EventArgs e)
    {
        if (Tab1.Width > 0 && Indicator.Width <= 0)
        {
            Indicator.WidthRequest = Tab1.Width;
            Indicator.TranslationX = Tab1.X;
        }
    }

    private void OnTabClicked(object sender, EventArgs e)
    {
        if (sender == Tab1)
            AnimateIndicatorTo(Tab1, "Conteúdo primeira aba. (1)");
        else
            AnimateIndicatorTo(Tab2, "Conteúdo segunda aba. (2)");
    }

    private void AnimateIndicatorTo(View target, string contentText)
    {
        if (target.Width <= 0)
            return;

        var startX = Indicator.TranslationX;
        var startW = Indicator.Width;

        var endX = target.Bounds.X;
        var endW = target.Width;

        var animation = new Animation();

        animation.WithConcurrent(v => Indicator.WidthRequest = v, start: startW, end: endW, Easing.CubicOut);
        animation.WithConcurrent(v => Indicator.TranslationX = v, start: startX, end: endX, Easing.CubicOut);

        this.Animate(name: "MoveIndicator",
            animation: animation,
            rate: ANIMATION_RATE,
            length: ANIMATION_DURATION,
            easing: Easing.CubicOut,
            finished: null,
            repeat: () => false);

        LblContent.Text = contentText;
    }
}