// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Wpf.Ui.Controls;

public class SliderHelper : DependencyObject
{
    private static readonly MouseButtonEventHandler PreviewMouseLeftButtonDownHandler = Slider_PreviewMouseLeftButtonDown;

    public static bool GetIsMoveToPointOnDragEnabled(DependencyObject obj) =>
        (bool)obj.GetValue(IsMoveToPointOnDragEnabledProperty);

    public static void SetIsMoveToPointOnDragEnabled(DependencyObject obj, bool value) =>
        obj.SetValue(IsMoveToPointOnDragEnabledProperty, value);

    public static readonly DependencyProperty IsMoveToPointOnDragEnabledProperty = DependencyProperty.RegisterAttached(
        "IsMoveToPointOnDragEnabled",
        typeof(bool),
        typeof(SliderHelper),
        new PropertyMetadata(false, OnIsMoveToPointOnDragEnabledChanged));

    private static void OnIsMoveToPointOnDragEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Slider slider)
        {
            if ((bool)e.NewValue)
            {
                slider.AddHandler(UIElement.PreviewMouseLeftButtonDownEvent, PreviewMouseLeftButtonDownHandler, true);
            }
            else
            {
                slider.RemoveHandler(UIElement.PreviewMouseLeftButtonDownEvent, PreviewMouseLeftButtonDownHandler);
            }
        }
    }

    private static void Slider_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Slider slider || !slider.IsMoveToPointEnabled)
        {
            return;
        }

        var track = slider.Template.FindName("PART_Track", slider) as Track;

        // If the user clicked directly on the Thumb, let standard WPF handling deal with it
        if (track?.Thumb == null || track.Thumb.IsMouseOver)
        {
            return;
        }

        track.Thumb.UpdateLayout();

        // Raise MouseLeftButtonDown directly on the Thumb to initiate mouse capture and drag mode
        track.Thumb.RaiseEvent(new MouseButtonEventArgs(e.MouseDevice, e.Timestamp, MouseButton.Left)
        {
            RoutedEvent = UIElement.MouseLeftButtonDownEvent,
            Source = track.Thumb
        });
    }
}