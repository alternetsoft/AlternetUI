using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Provides a list box that displays SVG image previews.
    /// </summary>
    public partial class SvgPreviewListBox : VirtualListBox
    {
        /// <summary>
        /// Adds an item with a title and SVG image.
        /// </summary>
        /// <param name="title">The title of the item.</param>
        /// <param name="svg">The SVG image for the item, or null.</param>
        /// <returns>The index of the added item.</returns>
        public virtual int AddSvg(string title, SvgImage? svg)
        {
            ListControlItem item = new ListControlItem(title);
            item.SetSvgImage(svg);
            return Add(item);
        }

        /// <summary>
        /// Adds all known SVG images.
        /// </summary>
        public virtual void AddKnownSvg()
        {
            var images = GetKnownImages().OrderBy(x => x.name);

            foreach (var (name, svg) in images)
            {
                AddSvg(name, svg);
            }
        }

        /// <summary>
        /// Enumerates the public static SVG images exposed by <see cref="KnownSvgImages"/>.
        /// </summary>
        /// <returns>An enumerable of property names and their corresponding <see cref="SvgImage"/> values.</returns>
        protected virtual IEnumerable<(string name, SvgImage image)> GetKnownImages()
        {
            var props = typeof(KnownSvgImages).GetProperties(BindingFlags.Static | BindingFlags.Public);

            foreach (var p in props)
            {
                if (p.PropertyType != typeof(SvgImage))
                    continue;

                if (p.GetValue(null) is not SvgImage value)
                    continue;

                yield return (p.Name, value);
            }
        }
    }
}
