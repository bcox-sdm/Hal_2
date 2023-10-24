using OxyPlot;
using OxyPlot.Annotations;

namespace Essentium3D.Hse240.API.Services.BedMappingGraph
{
    public class DelegateAnnotation : Annotation
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DelegateAnnotation"/> class.
        /// </summary>
        /// <param name="rendering">The rendering delegate.</param>
        public DelegateAnnotation(Action<IRenderContext> rendering)
        {
            this.Rendering = rendering;
        }

        /// <summary>
        /// Gets the rendering delegate.
        /// </summary>
        /// <value>
        /// The rendering.
        /// </value>
        public Action<IRenderContext> Rendering { get; private set; }

        /// <summary>
        /// Renders the annotation on the specified context.
        /// </summary>
        /// <param name="rc">The render context.</param>
        public override void Render(IRenderContext rc)
        {
            base.Render(rc);
            this.Rendering(rc);
        }

        /// <inheritdoc/>
        public override OxyRect GetClippingRect()
        {
            return OxyRect.Everything;
        }
    }
}
