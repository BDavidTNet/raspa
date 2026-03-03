using System.Reflection;

namespace ScratchManager.Utility
{
    public static class Mapper
    {

        public static TDestination Map<TSource, TDestination>(TSource source)
        where TSource : class
        where TDestination : class, new()
        {
            ArgumentNullException.ThrowIfNull(source);

            var destination = new TDestination();

            CopyProperties(source, destination);

            return destination;
        }

        public static TDestination Map<TSource1, TSource2, TDestination>(TSource1 source1, TSource2 source2)
        where TSource1 : class
        where TSource2 : class
        where TDestination : class, new()
        {
            ArgumentNullException.ThrowIfNull(source1);
            ArgumentNullException.ThrowIfNull(source2);

            var destination = new TDestination();

            CopyProperties(source1, destination);
            CopyProperties(source2, destination);

            return destination;
        }

        public static TDestination Map<TSource1, TSource2, TSource3, TDestination>(TSource1 source1, TSource2 source2, TSource3 source3)
        where TSource1 : class
        where TSource2 : class
        where TSource3 : class
        where TDestination : class, new()
        {
            
            ArgumentNullException.ThrowIfNull(source1);
            ArgumentNullException.ThrowIfNull(source2);
            ArgumentNullException.ThrowIfNull(source3);

            var destination = new TDestination();

            CopyProperties(source1, destination);
            CopyProperties(source2, destination);
            CopyProperties(source3, destination);

            return destination;
        }

        public static List<TDestination> Map<TSource, TDestination>(List<TSource> sourceList)
        where TSource : class
        where TDestination : class, new()
        {
            ArgumentNullException.ThrowIfNull(sourceList);

            var destinationList = new List<TDestination>();

            foreach (var source in sourceList)
            {
                var destination = Map<TSource, TDestination>(source);
                destinationList.Add(destination);
            }

            return destinationList;
        }

        private static void CopyProperties<TSource, TDestination>(TSource source, TDestination destination)
        {
            foreach (PropertyInfo sourceProperty in typeof(TSource).GetProperties())
            {
                PropertyInfo destinationProperty = typeof(TDestination).GetProperty(sourceProperty.Name)!;
                if (destinationProperty != null && destinationProperty.CanWrite)
                {
                    destinationProperty.SetValue(destination, sourceProperty.GetValue(source));
                }
            }
        }


    }
}
