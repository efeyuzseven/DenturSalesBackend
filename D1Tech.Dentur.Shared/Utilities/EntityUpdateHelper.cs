using System.Collections;
using System.Reflection;


namespace D1Tech.Dentur.Shared.Utilities
{
    public static class EntityUpdateHelper
    {
        /// <summary>
        /// Bir varlığı DTO'dan gelen değerlerle günceller, ancak sadece gerçekten değişen özellikler için.
        /// İç içe nesneleri ve koleksiyonları akıllıca işler.
        /// </summary>
        /// <typeparam name="TEntity">Varlık tipi</typeparam>
        /// <typeparam name="TDto">DTO tipi</typeparam>
        /// <param name="entity">Güncellenecek varlık</param>
        /// <param name="dto">Güncelleme değerlerini içeren DTO</param>
        /// <param name="propertyMappers">Belirli özellikler için isteğe bağlı özel eşleyiciler</param>
        /// <param name="ignoredProperties">Yok sayılacak özellik adlarının isteğe bağlı listesi</param>
        /// <returns>Herhangi bir özellik değiştiyse true, aksi takdirde false</returns>
        public static bool UpdateChangedProperties<TEntity, TDto>(
            TEntity entity,
            TDto dto,
            Dictionary<string, Action<TEntity, TDto>> propertyMappers = null,
            params string[] ignoredProperties)
            where TEntity : class
            where TDto : class
        {
            if (entity == null || dto == null)
                throw new ArgumentNullException(entity == null ? nameof(entity) : nameof(dto));

            bool hasChanges = false;
            var ignoredPropsSet = new HashSet<string>(ignoredProperties ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);

            // Sağlanmışsa özel özellik eşleyicilerini uygula
            if (propertyMappers != null)
            {
                foreach (var mapper in propertyMappers)
                {
                    if (!ignoredPropsSet.Contains(mapper.Key))
                    {
                        mapper.Value(entity, dto);
                        ignoredPropsSet.Add(mapper.Key); // İki kez işlememek için işaretliyoruz
                        hasChanges = true;
                    }
                }
            }

            // DTO'dan tüm kaynak özellikleri al
            var sourceProperties = typeof(TDto).GetProperties()
                .Where(p => p.CanRead && !ignoredPropsSet.Contains(p.Name))
                .ToList();

            foreach (var sourceProp in sourceProperties)
            {
                // Hedef varlıkta eşleşen özelliği bul
                var targetProp = typeof(TEntity).GetProperty(sourceProp.Name);

                // Hedef özellik yoksa veya yazılamıyorsa atla
                if (targetProp == null || !targetProp.CanWrite)
                    continue;

                // Değerleri al
                var sourceValue = sourceProp.GetValue(dto);
                var targetValue = targetProp.GetValue(entity);

                // Null değerleri işle
                if (sourceValue == null)
                {
                    if (targetValue != null && targetProp.PropertyType.IsClass)
                    {
                        targetProp.SetValue(entity, null);
                        hasChanges = true;
                    }
                    continue;
                }
                else if (targetValue == null)
                {
                    targetProp.SetValue(entity, sourceValue);
                    hasChanges = true;
                    continue;
                }

                // Sözlük kontrolü
                if (IsDictionary(sourceProp.PropertyType) && IsDictionary(targetProp.PropertyType))
                {
                    hasChanges |= UpdateDictionary(entity, targetProp, sourceValue, targetValue);
                }
                // Liste/koleksiyon kontrolü
                else if (IsCollection(sourceProp.PropertyType) && IsCollection(targetProp.PropertyType))
                {
                    hasChanges |= UpdateCollection(entity, targetProp, sourceValue, targetValue);
                }
                // Karmaşık nesne, özyinelemeli güncelleme
                else if (IsComplexType(sourceProp.PropertyType))
                {
                    hasChanges |= UpdateComplexObject(entity, targetProp, sourceValue, targetValue);
                }
                // Basit değer karşılaştırması
                else if (!Equals(sourceValue, targetValue))
                {
                    targetProp.SetValue(entity, sourceValue);
                    hasChanges = true;
                }
            }

            return hasChanges;
        }

        private static bool IsDictionary(Type type)
        {
            if (type.IsGenericType)
            {
                var genericTypeDef = type.GetGenericTypeDefinition();
                return genericTypeDef == typeof(Dictionary<,>) ||
                       genericTypeDef == typeof(IDictionary<,>);
            }
            return false;
        }

        private static bool IsCollection(Type type)
        {
            if (type.IsGenericType)
            {
                var genericTypeDef = type.GetGenericTypeDefinition();
                return genericTypeDef == typeof(List<>) ||
                       genericTypeDef == typeof(IList<>) ||
                       genericTypeDef == typeof(ICollection<>) ||
                       genericTypeDef == typeof(IEnumerable<>) ||
                       genericTypeDef == typeof(HashSet<>);
            }
            return typeof(IEnumerable).IsAssignableFrom(type) && type != typeof(string);
        }

        private static bool IsComplexType(Type type)
        {
            return !type.IsPrimitive &&
                   !type.IsEnum &&
                   type != typeof(string) &&
                   type != typeof(DateTime) &&
                   type != typeof(DateTimeOffset) &&
                   type != typeof(TimeSpan) &&
                   type != typeof(Guid) &&
                   !type.IsValueType &&
                   !IsCollection(type) &&
                   !IsDictionary(type);
        }

        private static bool UpdateDictionary(object entity, PropertyInfo targetProp, object sourceDict, object targetDict)
        {
            bool hasChanges = false;

            // Generic Dictionary tiplerini işle
            if (sourceDict is IDictionary sourceDictionary && targetDict is IDictionary targetDictionary)
            {
                // Kaldırılacak anahtarları kontrol et
                var keysToRemove = new List<object>();
                foreach (var key in targetDictionary.Keys)
                {
                    if (!sourceDictionary.Contains(key))
                    {
                        keysToRemove.Add(key);
                        hasChanges = true;
                    }
                }

                // Kaynakta olmayan anahtarları kaldır
                foreach (var key in keysToRemove)
                {
                    targetDictionary.Remove(key);
                }

                // Kaynaktan anahtarları ekle veya güncelle
                foreach (var key in sourceDictionary.Keys)
                {
                    var sourceValue = sourceDictionary[key];

                    if (!targetDictionary.Contains(key))
                    {
                        // Yeni anahtar, ekle
                        targetDictionary.Add(key, sourceValue);
                        hasChanges = true;
                    }
                    else
                    {
                        var targetValue = targetDictionary[key];

                        // Eğer hedef ve kaynak değerleri karmaşık nesnelerse, özyinelemeli güncelle
                        if (sourceValue != null && targetValue != null &&
                            IsComplexType(sourceValue.GetType()) && IsComplexType(targetValue.GetType()))
                        {
                            if (UpdateChangedProperties(targetValue, sourceValue))
                            {
                                hasChanges = true;
                            }
                        }
                        // Aksi takdirde, değerler farklıysa değiştir
                        else if (!Equals(sourceValue, targetValue))
                        {
                            targetDictionary[key] = sourceValue;
                            hasChanges = true;
                        }
                    }
                }

                return hasChanges;
            }

            // Bu belirli sözlük tipini işleyemezsek, doğrudan değiştirmeye geri dön
            if (!Equals(sourceDict, targetDict))
            {
                targetProp.SetValue(entity, sourceDict);
                return true;
            }

            return false;
        }

        private static bool UpdateCollection(object entity, PropertyInfo targetProp, object sourceList, object targetList)
        {
            bool hasChanges = false;

            // ICollection<T> ve benzer tipleri işle
            if (sourceList is IEnumerable sourceItems && targetList is IEnumerable targetItems)
            {
                var sourceElementType = GetCollectionElementType(sourceList.GetType());
                var targetElementType = GetCollectionElementType(targetList.GetType());

                // Her iki koleksiyon da geçerli element tiplerine sahipse
                if (sourceElementType != null && targetElementType != null)
                {
                    // Her iki tip için ID özelliğini varsa al
                    var sourceIdProp = GetIdProperty(sourceElementType);
                    var targetIdProp = GetIdProperty(targetElementType);

                    // Karşılaştırma için ID özellikleri varsa
                    if (sourceIdProp != null && targetIdProp != null &&
                        sourceIdProp.PropertyType == targetIdProp.PropertyType)
                    {
                        // Daha kolay işlem için koleksiyonları listelere dönüştür
                        var sourceItemsList = sourceItems.Cast<object>().ToList();
                        var targetItemsList = targetItems.Cast<object>().ToList();

                        // Hedef öğeler için ID'lere göre arama tablosu oluştur
                        var targetItemsById = new Dictionary<object, object>();
                        foreach (var item in targetItemsList)
                        {
                            if (item != null)
                            {
                                var id = targetIdProp.GetValue(item);
                                if (id != null && !targetItemsById.ContainsKey(id))
                                {
                                    targetItemsById[id] = item;
                                }
                            }
                        }

                        // Hangi hedef öğelerin tutulması gerektiğini izle
                        var targetItemsToKeep = new HashSet<object>();

                        // Kaynak öğeleri işle
                        foreach (var sourceItem in sourceItemsList)
                        {
                            if (sourceItem == null) continue;

                            var sourceId = sourceIdProp.GetValue(sourceItem);
                            if (sourceId == null) continue;

                            // Bu öğe hedef koleksiyonda var mı kontrol et
                            if (targetItemsById.TryGetValue(sourceId, out var existingItem))
                            {
                                // Mevcut öğeyi güncelle
                                if (UpdateChangedProperties(existingItem, sourceItem))
                                {
                                    hasChanges = true;
                                }

                                targetItemsToKeep.Add(existingItem);
                            }
                            else
                            {
                                // Bu yeni bir öğe
                                try
                                {
                                    // Hedef eleman tipinin yeni bir örneğini oluşturmayı dene
                                    var newItem = Activator.CreateInstance(targetElementType);
                                    UpdateChangedProperties(newItem, sourceItem);

                                    // Add metodunu veya direkt olarak koleksiyona ekle
                                    if (targetItems is IList targetCollection)
                                    {
                                        targetCollection.Add(newItem);
                                    }
                                    else
                                    {
                                        var addMethod = targetItems.GetType().GetMethod("Add");
                                        if (addMethod != null)
                                        {
                                            addMethod.Invoke(targetItems, new[] { newItem });
                                        }
                                    }

                                    hasChanges = true;
                                    targetItemsToKeep.Add(newItem);
                                }
                                catch (Exception)
                                {
                                    // Dinamik olarak oluşturup ekleyemezsek, tüm koleksiyonu değiştirmeye geri dön
                                    targetProp.SetValue(entity, sourceList);
                                    return true;
                                }
                            }
                        }

                        // Kaynakta olmayan öğeleri kaldır
                        if (targetItems is IList targetCollection2)
                        {
                            var itemsToRemove = targetItemsList
                                .Where(item => item != null && !targetItemsToKeep.Contains(item))
                                .ToList();

                            if (itemsToRemove.Any())
                            {
                                foreach (var item in itemsToRemove)
                                {
                                    targetCollection2.Remove(item);
                                }
                                hasChanges = true;
                            }
                        }

                        return hasChanges;
                    }
                }
            }

            // Akıllı güncellemeler yapamazsak, koleksiyonların eşit olup olmadığını kontrol et
            if (!AreCollectionsEqual(sourceList, targetList))
            {
                // Mevcut koleksiyonu değiştirmeyi dene
                if (targetList is IList targetCollection)
                {
                    targetCollection.Clear();

                    if (sourceList is IEnumerable sourceEnum)
                    {
                        foreach (var item in sourceEnum)
                        {
                            targetCollection.Add(item);
                        }
                    }
                }
                else
                {
                    // Değiştiremezsek, yerini al
                    targetProp.SetValue(entity, sourceList);
                }

                return true;
            }

            return false;
        }

        private static bool UpdateComplexObject(object entity, PropertyInfo targetProp, object sourceObject, object targetObject)
        {
            // Aynı referans veya zaten eşitse, yapacak bir şey yok
            if (ReferenceEquals(sourceObject, targetObject) || Equals(sourceObject, targetObject))
                return false;

            // Tipler eşleşiyorsa özyinelemeli güncellemeyi dene
            if (sourceObject.GetType().IsAssignableFrom(targetObject.GetType()) ||
                targetObject.GetType().IsAssignableFrom(sourceObject.GetType()))
            {
                if (UpdateChangedProperties(targetObject, sourceObject))
                {
                    return true;
                }
            }
            // Tipler eşleşmiyorsa, doğrudan değiştir
            else
            {
                targetProp.SetValue(entity, sourceObject);
                return true;
            }

            return false;
        }

        private static Type GetCollectionElementType(Type collectionType)
        {
            if (collectionType.IsGenericType)
            {
                return collectionType.GetGenericArguments()[0];
            }
            if (collectionType.IsArray)
            {
                return collectionType.GetElementType();
            }
            return null;
        }

        private static PropertyInfo GetIdProperty(Type type)
        {
            // Yaygın ID özellik adlarını ara
            foreach (var idName in new[] { "Id", "ID", $"{type.Name}Id", $"{type.Name}ID" })
            {
                var prop = type.GetProperty(idName);
                if (prop != null && prop.CanRead)
                {
                    return prop;
                }
            }

            // [Key] özniteliğini ara
            foreach (var prop in type.GetProperties())
            {
                if (prop.GetCustomAttributes(true).Any(a => a.GetType().Name == "KeyAttribute"))
                {
                    return prop;
                }
            }

            return null;
        }

        private static bool AreCollectionsEqual(object collection1, object collection2)
        {
            if (collection1 == null && collection2 == null) return true;
            if (collection1 == null || collection2 == null) return false;

            if (collection1 is ICollection c1 && collection2 is ICollection c2)
            {
                if (c1.Count != c2.Count) return false;

                // Her iki koleksiyon da IList'i uyguluyorsa, indekse göre karşılaştırabiliriz
                if (collection1 is IList list1 && collection2 is IList list2)
                {
                    for (int i = 0; i < list1.Count; i++)
                    {
                        if (!Equals(list1[i], list2[i])) return false;
                    }
                    return true;
                }

                // Aksi takdirde öğeleri karşılaştır (bu sırayı dikkate almaz)
                var enum1 = collection1 as IEnumerable;
                var enum2 = collection2 as IEnumerable;

                if (enum1 != null && enum2 != null)
                {
                    var items1 = enum1.Cast<object>().ToList();
                    var items2 = enum2.Cast<object>().ToList();

                    return items1.Count == items2.Count &&
                           items1.All(i1 => items2.Any(i2 => Equals(i1, i2)));
                }
            }

            // Varsayılan eşitlik kontrolü
            return Equals(collection1, collection2);
        }
    }
}
