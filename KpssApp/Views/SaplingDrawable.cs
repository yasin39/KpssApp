using Microsoft.Maui.Graphics;

namespace KpssApp.Views
{
    public class SaplingDrawable : IDrawable
    {
        private float _currentProgress;
        private float _dryness;

        public float TargetProgress { get; set; }
        public bool IsWithering { get; private set; }

        public bool IsAnimating
        {
            get { return IsWithering || Math.Abs(_currentProgress - TargetProgress) > 0.001f; }
        }

        public void StartWither()
        {
            IsWithering = true;
        }

        public void Reset()
        {
            _currentProgress = 0f;
            TargetProgress = 0f;
            _dryness = 0f;
            IsWithering = false;
        }

        public void Advance(float dt)
        {
            if (IsWithering)
            {
                _dryness += dt / 0.6f;
                if (_dryness >= 1f)
                {
                    _dryness = 0f;
                    _currentProgress = 0f;
                    TargetProgress = 0f;
                    IsWithering = false;
                }

                return;
            }

            float diff = TargetProgress - _currentProgress;
            _currentProgress += diff * Math.Min(1f, dt * 8f);

            if (Math.Abs(TargetProgress - _currentProgress) < 0.001f)
            {
                _currentProgress = TargetProgress;
            }
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            float w = dirtyRect.Width;
            float h = dirtyRect.Height;
            float cx = w / 2f;
            float cy = h / 2f;

            float size = Math.Min(w, h) - 24f;
            float left = cx - size / 2f;
            float top = cy - size / 2f;
            float strokeWidth = size * 0.06f;

            // Track halkası
            canvas.StrokeColor = Color.FromArgb("#EAF3DE");
            canvas.StrokeSize = strokeWidth;
            canvas.DrawEllipse(left, top, size, size);

            // İlerleme yayı (tepeden saat yönünde dolar)
            if (_currentProgress > 0f)
            {
                canvas.StrokeColor = Color.FromArgb("#3B6D11");
                canvas.StrokeSize = strokeWidth;
                canvas.StrokeLineCap = LineCap.Round;

                float start = 90f;
                float end = 90f - 360f * _currentProgress;
                canvas.DrawArc(left, top, size, size, start, end, true, false);
            }

            float groundY = cy + size * 0.22f;

            // Kuruma sırasında hafif eğilme + küçülme
            float tilt = 12f * _dryness;
            float shrink = 1f - 0.15f * _dryness;

            canvas.SaveState();
            canvas.Translate(cx, groundY);
            canvas.Rotate(tilt);
            canvas.Scale(shrink, shrink);
            canvas.Translate(-cx, -groundY);

            DrawSapling(canvas, cx, groundY, size);

            canvas.RestoreState();
        }

        private void DrawSapling(ICanvas canvas, float cx, float groundY, float size)
        {
            // Toprak
            canvas.FillColor = Color.FromArgb("#6B4F3A");
            canvas.FillEllipse(cx - size * 0.16f, groundY - size * 0.03f, size * 0.32f, size * 0.08f);

            // Büyüme: progress 0'ken bile %20, tam ilerlemede %100
            float growth = 0.20f + 0.80f * Math.Clamp(_currentProgress, 0f, 1f);

            float maxTrunkHeight = size * 0.30f;
            float trunkHeight = maxTrunkHeight * growth;
            float trunkWidth = size * 0.035f;
            float trunkTop = groundY - trunkHeight;

            // Gövde
            canvas.FillColor = Color.FromArgb("#6B4F3A");
            canvas.FillRoundedRectangle(cx - trunkWidth / 2f, trunkTop, trunkWidth, trunkHeight, trunkWidth / 2f);

            // Yapraklar (her zaman görünür, ilerledikçe büyür)
            float r = size * 0.13f * growth;

            var bark = Color.FromArgb("#6B4F3A");
            var leafLight = Lerp(Color.FromArgb("#97C459"), bark, _dryness);
            var leafDark = Lerp(Color.FromArgb("#3B6D11"), bark, _dryness);

            canvas.FillColor = leafLight;
            canvas.FillCircle(cx, trunkTop, r * 1.1f);

            canvas.FillColor = leafDark;
            canvas.FillCircle(cx - r * 0.7f, trunkTop + r * 0.4f, r * 0.8f);
            canvas.FillCircle(cx + r * 0.7f, trunkTop + r * 0.4f, r * 0.8f);

            canvas.FillColor = leafLight;
            canvas.FillCircle(cx, trunkTop - r * 0.5f, r * 0.75f);
        }

        private Color Lerp(Color a, Color b, float t)
        {
            float r = a.Red + (b.Red - a.Red) * t;
            float g = a.Green + (b.Green - a.Green) * t;
            float bl = a.Blue + (b.Blue - a.Blue) * t;
            return new Color(r, g, bl);
        }
    }
}