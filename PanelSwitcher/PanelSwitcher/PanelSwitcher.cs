using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace PanelSwitcherDemo
{
    public class PanelSwitcher : Panel
    {
        /// <summary>
        /// 选择的索引项
        /// </summary>
        public static readonly DependencyProperty SelectedIndexProperty =
            DependencyProperty.Register(nameof(SelectedIndex), typeof(int), typeof(PanelSwitcher),
                new PropertyMetadata(0, OnSelectedIndexChanged));

        public int SelectedIndex
        {
            get => (int)GetValue(SelectedIndexProperty);
            set => SetValue(SelectedIndexProperty, value);
        }

        /// <summary>
        /// 动画时间
        /// </summary>
        public static readonly DependencyProperty TransitionDurationProperty =
            DependencyProperty.Register(nameof(TransitionDuration), typeof(double), typeof(PanelSwitcher),
                new PropertyMetadata(400.0));

        public double TransitionDuration
        {
            get => (double)GetValue(TransitionDurationProperty);
            set => SetValue(TransitionDurationProperty, value);
        }

        private bool isAnimating;
        private int currentIndex;

        public PanelSwitcher()
        {
            //不显示超出部分
            ClipToBounds = true;

            Loaded += (s, e) =>
            {
                currentIndex = SelectedIndex;
                LayoutAll(SelectedIndex);
            };

            SizeChanged += (s, e) =>
            {
                isAnimating = false;
                currentIndex = SelectedIndex;
                LayoutAll(SelectedIndex);
            };
        }

        private static void OnSelectedIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var panelSwitcher = (PanelSwitcher)d;
            
            if (!panelSwitcher.IsLoaded)
            {
                return;
            }

            var newIndex = (int)e.NewValue;
            if (newIndex == panelSwitcher.currentIndex)
            {
                return;
            }

            panelSwitcher.SwitchTo(newIndex, newIndex > panelSwitcher.currentIndex);
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            var max = new Size();

            foreach (UIElement child in InternalChildren)
            {
                child.Measure(availableSize);

                max.Width = Math.Max(max.Width, child.DesiredSize.Width);
                max.Height = Math.Max(max.Height, child.DesiredSize.Height);
            }

            var availableWidth = double.IsInfinity(availableSize.Width) ? max.Width : availableSize.Width;
            var availableHeight = double.IsInfinity(availableSize.Height) ? max.Height : availableSize.Height;

            return new Size(availableWidth, availableHeight);
        }


        protected override Size ArrangeOverride(Size finalSize)
        {
            foreach (UIElement child in InternalChildren)
            {
                //子元素占满整个 PanelSwitcher 的可用区域
                child.Arrange(new Rect(0, 0, finalSize.Width, finalSize.Height));
            }

            return finalSize;
        }

        public void Next()
        {
            //不允许正在切换动画时点击切换
            if (isAnimating)
                return;

            if (InternalChildren.Count == 0) 
                return;

            SwitchTo((SelectedIndex + 1) % InternalChildren.Count, true);
        }

        public void Prev()
        {
            //不允许正在切换动画时点击切换
            if (isAnimating)
                return;

            if (InternalChildren.Count == 0)
                return;

            SwitchTo((SelectedIndex - 1 + InternalChildren.Count) % InternalChildren.Count, false);
        }

        public void GoTo(int index)
        {
            if (index < 0 || index >= InternalChildren.Count) 
                return;

            SwitchTo(index, index > SelectedIndex);
        }

        /// <summary>
        /// 切换
        /// </summary>
        /// <param name="newIndex"></param>
        /// <param name="forward"></param>
        private void SwitchTo(int newIndex, bool forward)
        {
            if (newIndex < 0 || newIndex >= InternalChildren.Count)
                return;

            if (newIndex == currentIndex)
                return;

            if (this.ActualWidth <= 0) 
                return;

            //获取子元素TranslateTransform
            int oldIndex = currentIndex;
            var oldTransform = GetTransform(InternalChildren[oldIndex]);
            var newTransform = GetTransform(InternalChildren[newIndex]);
            
            //指示开始动画
            isAnimating = true;

            //清掉上一页残留动画
            oldTransform.BeginAnimation(TranslateTransform.XProperty, null);
            //让上一页显示在当前位置中央
            oldTransform.X = 0;
            //清除下一页残留动画
            newTransform.BeginAnimation(TranslateTransform.XProperty, null);
            //让下一页显示在左/右外侧（超出的大小为元素的宽度）
            newTransform.X = forward ? this.ActualWidth : -this.ActualWidth;

            //动画间隔
            var duration = TimeSpan.FromMilliseconds(TransitionDuration);
            var ease = new CubicEase { EasingMode = EasingMode.EaseInOut };

            //退场动画
            var oldAnim = new DoubleAnimation(forward ? -this.ActualWidth : this.ActualWidth, duration) { EasingFunction = ease };
            oldAnim.Completed += (s, e) =>
            {
                isAnimating = false;
                ResetOffscreen(newIndex, this.ActualWidth);
            };

            //入场动画
            var newAnim = new DoubleAnimation(0, duration) { EasingFunction = ease };

            oldTransform.BeginAnimation(TranslateTransform.XProperty, oldAnim);
            newTransform.BeginAnimation(TranslateTransform.XProperty, newAnim);

            currentIndex = newIndex;
            SetValue(SelectedIndexProperty, newIndex);
        }

        /// <summary>
        /// 设置所有子元素的布局
        /// </summary>
        /// <param name="visibleIndex"></param>
        private void LayoutAll(int visibleIndex)
        {
            if (this.ActualWidth <= 0)
                return;

            for (int i = 0; i < InternalChildren.Count; i++)
            {
                var translateTransform = GetTransform(InternalChildren[i]);
                translateTransform.BeginAnimation(TranslateTransform.XProperty, null);

                //只有当前元素会显示在屏幕中央，其它元素会显示在屏幕外侧
                translateTransform.X = i == visibleIndex ? 0 : this.ActualWidth;
            }
        }

        private void ResetOffscreen(int visibleIndex, double width)
        {
            for (int i = 0; i < InternalChildren.Count; i++)
            {
                if (i == visibleIndex) 
                    continue;

                var translateTransform = GetTransform(InternalChildren[i]);
                translateTransform.BeginAnimation(TranslateTransform.XProperty, null);
                translateTransform.X = width; 
            }
        }

        private TranslateTransform GetTransform(UIElement uIElement)
        {
            if (uIElement.RenderTransform is TranslateTransform translateTransform)
                return translateTransform;
            translateTransform = new TranslateTransform();
            uIElement.RenderTransform = translateTransform;
            return translateTransform;
        }
    }

}
