using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace StarPass
{
    // 启动动画：星河汇聚粒子环 → 粗环 → 黑底欢迎文字 → 气泡欢迎页
    public partial class MainWindow
    {
        private readonly List<Particle> _particles = new();
        private const int ParticleCount = 260;
        // 圆环中心线半径（与 RingEllipse 300x300 一致，中心半径 150）
        private const double RingRadius = 150;
        private const double DotSize = 2.5;

        private async Task RunAnimationSequence()
        {
            // 阶段1：星河汇聚，粒子收拢到粗环中心线所在的圆周
            SpawnParticles();
            await AnimateParticlesToRing();
            await Task.Delay(200);

            // 阶段2：粗环淡入，同时粒子淡出并清除（两环同心同半径同宽，不叠加残留）
            await Task.WhenAll(
                Fade(RingStage, 0, 1, 800),
                FadeParticlesOut(400));
            ClearParticles();
            await Task.Delay(1200);

            // 阶段3：粗环淡出（粒子层已清空，不会残留点圈）
            await Fade(RingStage, 1, 0, 300);

            // 阶段4：黑底欢迎文字
            await Fade(BlackTextStage, 0, 1, 1000);
            await Task.Delay(2000);

            // 阶段5：浅蓝气泡欢迎页
            await Fade(BlackTextStage, 1, 0, 300);
            await Fade(WelcomeStage, 0, 1, 1000);
        }

        private void SpawnParticles()
        {
            ParticleCanvas.Children.Clear();
            _particles.Clear();

            var rnd = new Random();
            double w = ActualWidth;
            double h = ActualHeight;
            double half = DotSize / 2;

            for (int i = 0; i < ParticleCount; i++)
            {
                double angle = Math.PI * 2 * i / ParticleCount;
                double targetX = _center.X + RingRadius * Math.Cos(angle);
                double targetY = _center.Y + RingRadius * Math.Sin(angle);

                double startX = rnd.NextDouble() * w;
                double startY = rnd.NextDouble() * h;

                var dot = new Ellipse
                {
                    Width = DotSize,
                    Height = DotSize,
                    Fill = Brushes.White
                };
                Canvas.SetLeft(dot, startX - half);
                Canvas.SetTop(dot, startY - half);
                ParticleCanvas.Children.Add(dot);

                _particles.Add(new Particle
                {
                    Shape = dot,
                    Start = new Point(startX, startY),
                    Target = new Point(targetX, targetY)
                });
            }
        }

        private async Task AnimateParticlesToRing()
        {
            const int steps = 60;
            const int durationMs = 2200;
            int stepTime = durationMs / steps;
            double half = DotSize / 2;

            for (int s = 0; s <= steps; s++)
            {
                double t = (double)s / steps;
                double ease = 1 - Math.Pow(1 - t, 3); // 先快后慢

                foreach (var p in _particles)
                {
                    double x = p.Start.X + (p.Target.X - p.Start.X) * ease;
                    double y = p.Start.Y + (p.Target.Y - p.Start.Y) * ease;
                    Canvas.SetLeft(p.Shape, x - half);
                    Canvas.SetTop(p.Shape, y - half);
                }
                await Task.Delay(stepTime);
            }
        }

        private async Task FadeParticlesOut(int ms)
        {
            if (_particles.Count == 0) return;

            var tcs = new TaskCompletionSource<bool>();
            int done = 0;
            int total = _particles.Count;

            foreach (var p in _particles)
            {
                var anim = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(ms));
                anim.Completed += (s, e) =>
                {
                    done++;
                    if (done == total) tcs.SetResult(true);
                };
                p.Shape.BeginAnimation(UIElement.OpacityProperty, anim);
            }
            await tcs.Task;
        }

        private void ClearParticles()
        {
            ParticleCanvas.Children.Clear();
            _particles.Clear();
        }

        private class Particle
        {
            public Ellipse Shape { get; set; }
            public Point Start { get; set; }
            public Point Target { get; set; }
        }
    }
}
