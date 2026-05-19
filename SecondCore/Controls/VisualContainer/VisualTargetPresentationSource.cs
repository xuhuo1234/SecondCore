using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace SecondCore.Controls
{
    //public class VisualTargetPresentationSource : PresentationSource
    //{
    //    private VisualTarget m_VisualTarget;
    //    public VisualTargetPresentationSource(HostVisual hostVisual)
    //    {
    //        m_VisualTarget = new VisualTarget(hostVisual);
    //    }
    //    public override Visual RootVisual
    //    {
    //        get
    //        {
    //            return m_VisualTarget.RootVisual;
    //        }
    //        set
    //        {
    //            Visual oldRoot = m_VisualTarget.RootVisual;

    //            // Set the root visual of the VisualTarget. This visual will
    //            // now be used to visually compose the scene.
    //            m_VisualTarget.RootVisual = value;
    //            // Tell the PresentationSource that the root visual has
    //            // changed. This kicks off a bunch of stuff like the
    //            // Loaded event.
    //            RootChanged(oldRoot, value);
    //            // Kickoff layout...
    //            UIElement rootElement = value as UIElement;
    //            if (rootElement != null)
    //            {
    //                rootElement.Measure(new Size(Double.PositiveInfinity,Double.PositiveInfinity));
    //                rootElement.Arrange(new Rect(rootElement.DesiredSize));
    //            }
    //        }
    //    }

    //    protected override CompositionTarget GetCompositionTargetCore()
    //    {
    //        return m_VisualTarget;
    //    }

    //    public override bool IsDisposed
    //    {
    //        get
    //        {
    //            // We don't support disposing this object.
    //            return false;
    //        }
    //    }
       
    //}
}
