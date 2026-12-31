namespace Ypdf.Desktop.Infrastructure.Geometry;

internal interface ITransform<T>
{
    T Transform(T obj);
}
