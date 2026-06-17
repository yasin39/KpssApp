using Microsoft.Maui.Graphics;

namespace KpssApp.Views
{
    /// <summary>
    /// "Orman" ekranındaki son 7 günün günlük odak süresini dikey çubuklar halinde çizer.
    /// Çubuk yükseklikleri, haftanın en yüksek değerine göre oranlanır (göreli görselleştirme).
    /// </summary>
    /// <remarks>
    /// Veri (<see cref="Minutes"/> ve <see cref="Labels"/>) <see cref="GraphicsView"/>
    /// binding desteklemediği için code-behind tarafından doldurulur; ardından
    /// <see cref="GraphicsView.Invalidate"/> ile yeniden çizim tetiklenir.
    /// </remarks>
    public class WeeklyBarDrawable : IDrawable
    {
        /// <summary>Son 7 günün günlük odak dakikaları; indeks 0 en eski, indeks 6 bugün.</summary>
        public int[] Minutes { get; set; } = new int[7];

        /// <summary>Çubukların altında gösterilen gün kısaltmaları; <see cref="Minutes"/> ile aynı sırada.</summary>
        public string[] Labels { get; set; } = new string[7];

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            float w = dirtyRect.Width;
            float h = dirtyRect.Height;

            float labelArea = 22f;
            float topPadding = 8f;
            float chartHeight = h - labelArea - topPadding;

            int count = Minutes.Length;
            float slot = w / count;
            float barWidth = slot * 0.5f;

            int max = 0;
            foreach (var m in Minutes)
            {
                if (m > max)
                {
                    max = m;
                }
            }

            for (int i = 0; i < count; i++)
            {
                float cx = slot * i + slot / 2f;
                float left = cx - barWidth / 2f;

                // Zemin (boş çubuk izi)
                canvas.FillColor = Color.FromArgb("#EAF3DE");
                canvas.FillRoundedRectangle(left, topPadding, barWidth, chartHeight, barWidth / 2f);

                // Dolu çubuk
                if (max > 0 && Minutes[i] > 0)
                {
                    float ratio = Minutes[i] / (float)max;
                    float barHeight = chartHeight * ratio;
                    float top = topPadding + (chartHeight - barHeight);

                    canvas.FillColor = Color.FromArgb("#3B6D11");
                    canvas.FillRoundedRectangle(left, top, barWidth, barHeight, barWidth / 2f);
                }

                // Gün etiketi
                canvas.FontColor = Color.FromArgb("#888780");
                canvas.FontSize = 11f;
                canvas.DrawString(
                    Labels[i] ?? string.Empty,
                    slot * i,
                    h - labelArea,
                    slot,
                    labelArea,
                    HorizontalAlignment.Center,
                    VerticalAlignment.Center);
            }
        }
    }
}