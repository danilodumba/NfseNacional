#if NETSTANDARD2_1
// Permite o uso de propriedades 'init' e records em netstandard2.1.
namespace System.Runtime.CompilerServices
{
    using System.ComponentModel;

    [EditorBrowsable(EditorBrowsableState.Never)]
    internal static class IsExternalInit
    {
    }
}
#endif
