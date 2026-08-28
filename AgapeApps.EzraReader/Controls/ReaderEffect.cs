namespace AgapeApps.EzraReader.Controls;

using PointerEventArgs = Syncfusion.Maui.Toolkit.Internals.PointerEventArgs;

internal sealed class BaruchEffect : SfEffectsView, ITouchListener, IGestureListener
{
    public BaruchEffect()
    {
        HorizontalOptions = LayoutOptions.Fill;
        TouchDownEffects = SfEffects.Ripple;
    }

    public new void OnTouch(PointerEventArgs e)
    {
        if (e.Action == PointerActions.Entered)
        {
            Point touchPoint = e.TouchPoint;
            int x = (int)touchPoint.X;
            touchPoint = e.TouchPoint;
            int y = (int)touchPoint.Y;
            this.ApplyEffects(SfEffects.Highlight, rippleStartPoint: new System.Drawing.Point?(new System.Drawing.Point(x, y)));
        }
        else if (e.Action == PointerActions.Released)
            this.Reset();
        else if (e.Action == PointerActions.Cancelled)
            this.Reset();
        else if (e.Action == PointerActions.Exited)
        {
            this.Reset();
        }
        else
        {
            if (e.Action != PointerActions.Pressed)
                return;
            Point touchPoint = e.TouchPoint;
            int x = (int)touchPoint.X;
            touchPoint = e.TouchPoint;
            int y = (int)touchPoint.Y;
            this.ApplyEffects(rippleStartPoint: new System.Drawing.Point?(new System.Drawing.Point(x, y)));
        }
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();

        if (Content != null)
            Content.BindingContext = BindingContext;
    }


    internal void ForceRemoveEffects() => this.Reset();
}