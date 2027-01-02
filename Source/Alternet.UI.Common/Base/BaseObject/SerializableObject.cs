using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;

using Microsoft.Data.Sqlite;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a delegate that retrieves the value of a field from an instance of an object.
    /// </summary>
    /// <param name="instance">The instance of the object from which to retrieve the field value.</param>
    /// <returns>The value of the field.</returns>
    public delegate object? InstanceFieldGetter(object instance);

    /// <summary>
    /// Represents a delegate that retrieves the value of a field from an instance of an object,
    /// with generic type parameters for the instance and field types.
    /// </summary>
    /// <typeparam name="TInstance">The type of the instance.</typeparam>
    /// <typeparam name="TField">The type of the field.</typeparam>
    /// <param name="instance">The instance of the object from which to retrieve the field value.</param>
    /// <returns>The value of the field.</returns>
    public delegate TField? InstanceFieldGetter<TInstance, TField>(TInstance instance);

    /// <summary>
    /// Represents a delegate that retrieves the value of a boolean field from an instance of an object.
    /// </summary>
    /// <param name="instance">The instance of the object from which to retrieve the boolean field value.</param>
    /// <returns>The value of the boolean field.</returns>
    public delegate bool? InstanceBoolFieldGetter(object instance);

    /// <summary>
    /// Represents a delegate that sets the value of a field on an instance of an object.
    /// </summary>
    /// <param name="instance">The instance of the object on which to set the field value.</param>
    /// <param name="value">The value to set for the field.</param>
    public delegate void InstanceFieldSetter(object instance, object? value);

    /// <summary>
    /// Represents a delegate that sets the value of a field on an instance of an object,
    /// with generic type parameters for the instance and field types.
    /// </summary>
    /// <typeparam name="TInstance">The type of the instance.</typeparam>
    /// <typeparam name="TField">The type of the field.</typeparam>
    /// <param name="instance">The instance of the object on which to set the field value.</param>
    /// <param name="value">The value to set for the field.</param>
    public delegate void InstanceFieldSetter<TInstance, TField>(TInstance instance, TField? value);

    /// <summary>
    /// Represents a delegate that sets the value of a boolean field on an instance of an object.
    /// </summary>
    /// <param name="instance">The instance of the object on which to set the boolean field value.</param>
    /// <param name="value">The boolean value to set for the field.</param>
    public delegate void InstanceBoolFieldSetter(object instance, bool? value);

    /// <summary>
    /// Represents the definition of an object field, including its name, type, and getter/setter delegates.
    /// </summary>
    public record InstanceFieldDescriptor
    {
        private Type type = typeof(object);
        private bool typeRegistryLoaded = false;
        private PropertyBag.TypeRegistryItem? typeRegistry;

        /// <summary>
        /// Initializes a new instance of the <see cref="InstanceFieldDescriptor"/>
        /// class with the specified field name, type, getter delegate, and setter delegate.
        /// </summary>
        /// <param name="name">The name of the field.</param>
        /// <param name="type">The .NET data type of the field.</param>
        /// <param name="getValue">The delegate that retrieves the value of
        /// the field from an instance of the object.</param>
        /// <param name="setValue">The delegate that sets the value of
        /// the field on an instance of the object.</param>
        [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
        public InstanceFieldDescriptor(
            string name,
            Type type,
            InstanceFieldGetter getValue,
            InstanceFieldSetter? setValue)
        {
            Name = name;
            FieldType = type;
            GetValue = getValue;
            SetValue = setValue;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InstanceFieldDescriptor"/>
        /// class with the specified field name, boolean getter delegate, and boolean setter delegate.
        /// </summary>
        /// <param name="name">The name of the field.</param>
        /// <param name="getValue">The delegate that retrieves the boolean value of the
        /// field from an instance of the object.</param>
        /// <param name="setValue">The delegate that sets the boolean value of the field
        /// on an instance of the object.</param>
        [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
        public InstanceFieldDescriptor(
            string name,
            InstanceBoolFieldGetter getValue,
            InstanceBoolFieldSetter? setValue)
        {
            Name = name;
            FieldType = typeof(bool);
            GetValue = (instance) => getValue(instance);
            SetValue = (instance, value) => setValue?.Invoke(instance, (bool?)value);
        }

        /// <summary>
        /// Creates a new instance of the <see cref="InstanceFieldDescriptor"/> class
        /// with the specified field name, getter delegate, and setter delegate.
        /// </summary>
        /// <typeparam name="TInstance">The type of the instance containing the field.</typeparam>
        /// <typeparam name="TField">The type of the field.</typeparam>
        /// <param name="name">The name of the field.</param>
        /// <param name="getValue">The delegate that retrieves the value
        /// of the field from an instance of the object.</param>
        /// <param name="setValue">The delegate that sets the value
        /// of the field on an instance of the object.</param>
        /// <param name="isSerialized">The delegate that determines whether
        /// the field should be included in serialization.</param>
        /// <returns>A new instance of the <see cref="InstanceFieldDescriptor"/> class.</returns>
        public static InstanceFieldDescriptor Create<TInstance, TField>(
            string name,
            InstanceFieldGetter<TInstance, TField> getValue,
            InstanceFieldSetter<TInstance, TField>? setValue = null,
            Func<TInstance, bool>? isSerialized = null)
        {
            var result = new InstanceFieldDescriptor(
                name,
                typeof(TField),
                (instance) => getValue((TInstance)instance),
                (instance, value) => setValue?.Invoke((TInstance)instance, (TField?)value)
            );

            result.IsSerialized = isSerialized != null ? (instance) => isSerialized((TInstance)instance) : null;
            return result;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InstanceFieldDescriptor"/> class.
        /// </summary>
        public InstanceFieldDescriptor()
        {
        }

        /// <summary>
        /// Gets or sets the name of the field.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets the .NET data type of the field.
        /// </summary>
        public required Type FieldType
        {
            get => type;
            set
            {
                if (type == value)
                    return;
                type = value;
                typeRegistryLoaded = false;
                typeRegistry = null;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the field's data type is <see cref="SerializableObject"/>.
        /// </summary>
        public virtual bool IsSerializableObject => typeof(SerializableObject).IsAssignableFrom(FieldType);

        /// <summary>
        /// Gets the name of the field with an optional prefix.
        /// </summary>
        /// <param name="prefix">The optional prefix to prepend to the field name.</param>
        /// <returns>The field name with the prefix if provided; otherwise, the field name.</returns>
        public string NameWithPrefix(string? prefix)
        {
            if (prefix is null || prefix.Length == 0)
                return Name;
            return prefix + "." + Name;
        }

        /// <summary>
        /// Gets the type registry item associated with the field's data type.
        /// </summary>
        /// <returns>The type registry item if found; otherwise, null.</returns>
        protected virtual PropertyBag.TypeRegistryItem? GetTypeRegistry()
        {
            if (typeRegistryLoaded)
                return typeRegistry;
            typeRegistryLoaded = true;
            typeRegistry = PropertyBag.TypeRegistry.GetValueOrDefault(FieldType);
            return typeRegistry;
        }

        /// <summary>
        /// Gets field value from the property bag and saves it to the specified instance of the object.
        /// </summary>
        /// <param name="propertyBag">The property bag to retrieve the value from.</param>
        /// <param name="instance">The instance of the object to save the value to.</param>
        /// <param name="prefix">An optional prefix for the property names.</param>
        /// <returns>True if the value was successfully saved; otherwise, false.</returns>
        public virtual bool BagToInstance(IPropertyBag propertyBag, object instance, string? prefix = null)
        {
            var typeRegistry = GetTypeRegistry();

            if (typeRegistry is null)
            {
                if (propertyBag.TryGetProperty(NameWithPrefix(prefix), out var value))
                {
                    if (SetValue is null)
                        return false;
                    SetValue.Invoke(instance, value);
                    return true;
                }
                else
                    return false;
            }

            return typeRegistry.ToInstance(propertyBag, instance, this, prefix);
        }

        /// <summary>
        /// Gets field value from the specified instance of the object and saves it to the property bag.
        /// </summary>
        /// <param name="propertyBag">The property bag to save the value to.</param>
        /// <param name="instance">The instance of the object to retrieve the value from.</param>
        /// <param name="prefix">An optional prefix for the property names.</param>
        /// <returns>True if the value was successfully saved; otherwise, false.</returns>
        public virtual bool BagFromInstance(IPropertyBag propertyBag, object instance, string? prefix = null)
        {
            var typeRegistry = GetTypeRegistry();

            if (typeRegistry is null)
            {
                if (GetValue is not null)
                {
                    var value = GetValue.Invoke(instance);

                    if (value is not null)
                    {
                        propertyBag.SetProperty(NameWithPrefix(prefix), value);
                        return true;
                    }
                }

                return propertyBag.Remove(NameWithPrefix(prefix));
            }

            return typeRegistry.FromInstance(propertyBag, instance, this, prefix);
        }

        /// <summary>
        /// Gets or sets the delegate that retrieves the value of the field from an instance of the object.
        /// </summary>
        public required InstanceFieldGetter GetValue { get; set; }

        /// <summary>
        /// Gets or sets the delegate that retrieves the default value of the field.
        /// </summary>
        public InstanceFieldGetter? GetDefaultValue { get; set; }

        /// <summary>
        /// Gets or sets the delegate that determines whether the field should be included in serialization.
        /// </summary>
        public Func<object, bool>? IsSerialized { get; set; }

        /// <summary>
        /// Gets or sets the delegate that sets the value of the field on an instance of the object.
        /// </summary>
        public InstanceFieldSetter? SetValue { get; set; }

        /// <summary>
        /// Gets the value of the field from the specified instance of the object,
        /// or returns null if the getter delegate is not defined.
        /// </summary>
        /// <param name="instance">The instance of the object to retrieve the value from.</param>
        /// <returns>The value of the field, or null if the getter delegate is not defined.</returns>
        public object? GetValueOrNull(object instance)
        {
            if (GetValue is null)
                return null;
            return GetValue(instance);
        }
    }

    /// <summary>
    /// Specifies the purpose of a field descriptor, indicating whether it is used for inspection,
    /// serialization, deserialization, or cloning.
    /// </summary>
    public enum FieldDescriptorPurpose
    {
        /// <summary>
        /// Indicates that the field descriptor is used for inspection purposes,
        /// such as displaying field information in a user interface such as a property grid.
        /// </summary>
        Inspection,

        /// <summary>
        /// Indicates that the field descriptor is used for serialization purposes,
        /// such as converting the object's state to a JSON or XML representation.
        /// </summary>
        Serialization,

        /// <summary>
        /// Indicates that the field descriptor is used for deserialization purposes,
        /// such as reconstructing the object's state from a JSON or XML representation.
        /// </summary>
        Deserialization,

        /// <summary>
        /// Indicates that the field descriptor is used for cloning purposes,
        /// such as creating a deep copy of the object's state.
        /// </summary>
        Cloning,
    }

    /// <summary>
    /// Represents the context for a field descriptor, including its purpose
    /// (inspection, serialization, deserialization, or cloning).
    /// </summary>
    public record FieldDescriptorContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FieldDescriptorContext"/> class
        /// with the specified purpose.
        /// </summary>
        /// <param name="purpose">The purpose of the field descriptor.</param>
        public FieldDescriptorContext(FieldDescriptorPurpose purpose)
        {
            Purpose = purpose;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FieldDescriptorContext"/> class.
        /// </summary>
        public FieldDescriptorContext()
        {
        }

        /// <summary>
        /// Gets or sets the purpose of the field descriptor, indicating whether it is used for inspection,
        /// serialization, deserialization, or cloning.
        /// </summary>
        public FieldDescriptorPurpose Purpose { get; set; }
    }

    /// <summary>
    /// Represents an object that can be serialized to and deserialized from a
    /// property bag or JSON/XML string representation.
    /// This is an abstract base class that provides a common interface for serialization and deserialization.
    /// You need to implement the LoadFrom and SaveTo methods in derived classes to define how the
    /// object's state is saved and loaded.
    /// </summary>
    public abstract partial class SerializableObject : ImmutableObject, IPropertyBagSerialize
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SerializableObject"/> class.
        /// </summary>
        public SerializableObject()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SerializableObject"/> class
        /// with the specified unique id.
        /// </summary>
        /// <param name="uniqueId">The unique identifier for the new instance.</param>
        public SerializableObject(ObjectUniqueId uniqueId)
            : base(uniqueId)
        {
        }

        /// <summary>
        /// Gets or sets a JSON string representation of the current state of this instance.
        /// </summary>
        [Browsable(false)]
        public virtual string AsJsonString
        {
            get
            {
                return AsPropertyBag.AsJsonString;
            }

            set
            {
                IPropertyBag propertyBag = CreatePropertyBag();
                propertyBag.AsJsonString = value;
                LoadFrom(new SerializableObjectContext(propertyBag));
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="IPropertyBag"/> representation of the current state of this instance.
        /// </summary>
        [Browsable(false)]
        public virtual IPropertyBag AsPropertyBag
        {
            get
            {
                IPropertyBag propertyBag = CreatePropertyBag();
                SaveTo(new SerializableObjectContext(propertyBag));
                return propertyBag;
            }

            set
            {
                LoadFrom(new SerializableObjectContext(value));
            }
        }

        /// <summary>
        /// Gets or sets a XML string representation of the current state of this instance.
        /// </summary>
        [Browsable(false)]
        public virtual string AsXmlString
        {
            get
            {
                return AsPropertyBag.AsXmlString;
            }

            set
            {
                IPropertyBag propertyBag = CreatePropertyBag();
                propertyBag.AsXmlString = value;
                AsPropertyBag = propertyBag;
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="ISerializableObjectManager"/> instance
        /// used for managing the serialization and deserialization of this instance.
        /// </summary>
        public virtual ISerializableObjectManager? SerializableObjectManager { get; set; }

        /// <summary>
        /// Gets a read-only list of <see cref="InstanceFieldDescriptor"/> instances
        /// that describe the fields of this object.
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<InstanceFieldDescriptor>? GetFieldDescriptors(FieldDescriptorContext context) => null;

        /// <summary>
        /// Gets a read-only list of <see cref="InstanceFieldDescriptor"/> instances
        /// that describe the fields of this object and its nested <see cref="SerializableObject"/> instances.
        /// </summary>
        /// <param name="context"> The context for field descriptor retrieval. </param>
        /// <returns>A read-only list of flattened field descriptors.</returns>
        public virtual IEnumerable<InstanceFieldDescriptor>? GetFlattenedFieldDescriptors(FieldDescriptorContext context)
        {
            var descriptors = GetFieldDescriptors(context);

            if (descriptors is null)
                yield break;

            foreach (var descriptor in descriptors)
            {
                if (descriptor.IsSerializableObject)
                {
                    var value = descriptor.GetValueOrNull(this);
                    if (value is SerializableObject serializableObject)
                    {
                        var nestedDescriptors = serializableObject.GetFlattenedFieldDescriptors(context);
                        if (nestedDescriptors is not null)
                        {
                            foreach (var nestedDescriptor in nestedDescriptors)
                            {
                                yield return new InstanceFieldDescriptor(
                                    descriptor.Name + "." + nestedDescriptor.Name,
                                    nestedDescriptor.FieldType,
                                    (instance) =>
                                    {
                                        var nestedObject = descriptor.GetValueOrNull(instance);
                                        if (nestedObject is null)
                                            return null;
                                        return nestedDescriptor.GetValue(nestedObject);
                                    },
                                    (instance, value) =>
                                    {
                                        var nestedObject = descriptor.GetValueOrNull(instance);
                                        if (nestedObject is null)
                                            return;
                                        nestedDescriptor.SetValue?.Invoke(nestedObject, value);
                                    });
                            }
                        }
                    }
                }
                else
                {
                    yield return descriptor;
                }
            }
        }

        /// <summary>
        /// Gets a read-only list of field descriptor names for this object.
        /// </summary>
        /// <param name="descriptors">The field descriptors.</param>
        /// <returns>A read-only list of field descriptor names.</returns>
        public virtual IEnumerable<(string Name, object? Value)> GetFieldNamesAndValues(
            IEnumerable<InstanceFieldDescriptor>? descriptors)
        {
            if (descriptors is null)
                yield break;
            foreach (var descriptor in descriptors)
            {
                yield return (descriptor.Name, descriptor.GetValue(this));
            }
        }

        /// <summary>
        /// Gets a read-only list of field descriptor names for this object.
        /// </summary>
        /// <param name="descriptors">The field descriptors.</param>
        /// <returns>A read-only list of field descriptor names.</returns>
        public virtual IEnumerable<string> GetFieldNames(IEnumerable<InstanceFieldDescriptor>? descriptors)
        {
            if (descriptors is null)
                yield break;
            foreach (var descriptor in descriptors)
            {
                yield return descriptor.Name;
            }
        }

        /// <summary>
        /// Creates a new instance of <see cref="IPropertyBag"/> for serialization and deserialization.
        /// </summary>
        /// <returns>A new instance of <see cref="IPropertyBag"/>.</returns>
        public virtual IPropertyBag CreatePropertyBag()
        {
            var result = PropertyBag.Create();
            result.SerializationManager = SerializableObjectManager;
            return result;
        }

        /// <summary>
        /// Loads the current state of this instance from the specified <see cref="ISerializableObjectContext"/>.
        /// </summary>
        /// <param name="context">The serialization context.</param>
        /// <param name="descriptors">The field descriptors.</param>
        /// <returns><c>true</c> if the state was successfully loaded; otherwise, <c>false</c>.</returns>
        public virtual bool LoadFrom(
            ISerializableObjectContext? context,
            IEnumerable<InstanceFieldDescriptor> descriptors)
        {
            if (context == null)
                return false;

            var propertyBag = context.PropertyBag;

            if (propertyBag == null)
                return false;

            var prefix = context.Prefix;

            if (prefix is not null)
                prefix += ".";
            else
                prefix = "";

            return DoInsideTransaction(() =>
            {
                var result = false;

                foreach (var descriptor in descriptors)
                {
                    result |= propertyBag.ToInstance(this, descriptor, prefix);
                }

                return result;
            });
        }

        /// <summary>
        /// Saves the current state of this instance to the specified <see cref="ISerializableObjectContext"/>.
        /// </summary>
        /// <param name="context">The serialization context.</param>
        /// <param name="descriptors">The field descriptors.</param>
        /// <returns><c>true</c> if the state was successfully saved; otherwise, <c>false</c>.</returns>
        public virtual bool SaveTo(
            ISerializableObjectContext? context,
            IEnumerable<InstanceFieldDescriptor> descriptors)
        {
            if (context == null)
                return false;

            var propertyBag = context.PropertyBag;

            if (propertyBag == null)
                return false;

            var prefix = context.Prefix;

            if (prefix is not null)
                prefix += ".";
            else
                prefix = "";

            var result = false;

            foreach (var descriptor in descriptors)
            {
                if (descriptor.IsSerialized is not null && !descriptor.IsSerialized(this))
                    continue;
                result |= propertyBag.FromInstance(this, descriptor, prefix);
            }

            return result;
        }


        /// <inheritdoc/>
        public virtual bool LoadFrom(ISerializableObjectContext? context)
        {
            if (context is null)
                return false;
            var descriptorContext = new FieldDescriptorContext(FieldDescriptorPurpose.Deserialization);
            var descriptors = GetFieldDescriptors(descriptorContext);
            if (descriptors == null)
                return false;
            return LoadFrom(context, descriptors);
        }

        /// <inheritdoc/>
        public virtual bool SaveTo(ISerializableObjectContext? context)
        {
            if (context is null)
                return false;

            var descriptorContext = new FieldDescriptorContext(FieldDescriptorPurpose.Serialization);
            var descriptors = GetFieldDescriptors(descriptorContext);
            if (descriptors == null)
                return false;
            return SaveTo(context, descriptors);
        }

        /// <summary>
        /// Saves the current state of this instance to a string representation in the specified format.
        /// </summary>
        /// <param name="s">The output string representation of the current state.</param>
        /// <param name="format">The format in which to save the current state.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool SaveToString(out string s, SerializableSaveFormat format = SerializableSaveFormat.Json)
        {
            switch (format)
            {
                case SerializableSaveFormat.Json:
                    s = AsJsonString;
                    return true;
                case SerializableSaveFormat.Xml:
                    s = AsXmlString;
                    return true;
                default:
                    s = string.Empty;
                    return false;
            }
        }

        /// <summary>
        /// Loads the state of this instance from a string representation in the specified format.
        /// </summary>
        /// <param name="s">The input string representation of the state.</param>
        /// <param name="format">The format in which the state is represented.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool LoadFromString(string? s, SerializableLoadFormat format = SerializableLoadFormat.Json)
        {
            if (s is null || s.Length == 0)
                return false;

            switch (format)
            {
                case SerializableLoadFormat.Json:
                    AsJsonString = s;
                    return true;
                case SerializableLoadFormat.Xml:
                    AsXmlString = s;
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Saves the current state of this instance to a file in the specified format.
        /// This method attempts to determine the format based on the file extension if the format is not specified.
        /// If file extension is missing, it appends the appropriate extension based on the specified format.
        /// </summary>
        /// <param name="fileName">The name of the file to which the state will be saved.</param>
        /// <param name="format">The format in which to save the current state.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool SaveToFileSmart(string? fileName, SerializableSaveFormat? format = SerializableSaveFormat.Json)
        {
            if (fileName is null || fileName.Length == 0)
                return false;

            if (format is null)
            {
                var ext = PathUtils.GetExtensionLower(fileName);

                switch (ext)
                {
                    case "json":
                        format = SerializableSaveFormat.Json;
                        break;
                    case "xml":
                        format = SerializableSaveFormat.Xml;
                        break;
                    case "sqlite":
                        format = SerializableSaveFormat.Sqlite;
                        break;
                    default:
                        return false;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(Path.GetExtension(fileName)))
                {
                    switch (format)
                    {
                        case SerializableSaveFormat.Xml:
                            fileName += ".xml";
                            break;
                        case SerializableSaveFormat.Json:
                            fileName += ".json";
                            break;
                        case SerializableSaveFormat.Sqlite:
                            fileName += ".sqlite";
                            break;
                        default:
                            return false;
                    }
                }
            }

            return SaveToFile(fileName, format.Value);
        }

        /// <summary>
        /// Saves the current state of this instance to a file in the specified format.
        /// </summary>
        /// <param name="fileName">The name of the file to which the state will be saved.</param>
        /// <param name="format">The format in which to save the current state.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool SaveToFile(string? fileName, SerializableSaveFormat format = SerializableSaveFormat.Json)
        {
            if (fileName is null || fileName.Length == 0)
                return false;

            if (format == SerializableSaveFormat.Sqlite)
            {
                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                }

                var connection = SqliteHelper.Instance.CreateConnection(fileName);
                connection.Open();
                var result = SaveToDatabase(connection);
                connection.Close();
                SqliteConnection.ClearPool(connection);
                connection.Dispose();
                return result;
            }

            using var fileStream = FileSystem.Create(fileName);
            return SaveToStream(fileStream, format);
        }

        /// <summary>
        /// Saves the current state of this instance to a SQLite database using the provided connection.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool SaveToDatabase(SqliteConnection connection)
        {
            return false;
        }

        /// <summary>
        /// Loads the state of this instance from a SQLite database using the provided connection.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool LoadFromDatabase(SqliteConnection connection)
        {
            return false;
        }

        /// <summary>
        /// Loads the state of this instance from a file in the specified format.
        /// </summary>
        /// <param name="fileName">The name of the file from which the state will be loaded.</param>
        /// <param name="format">The format in which the state is represented.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool LoadFromFile(string? fileName, SerializableLoadFormat format = SerializableLoadFormat.Json)
        {
            if (format == SerializableLoadFormat.Sqlite)
            {
                return LoadFromSqliteFile(fileName);
            }

            if (fileName is null || fileName.Length == 0 || !File.Exists(fileName))
                return false;

            using var fileStream = FileSystem.OpenRead(fileName);
            return LoadFromStream(fileStream, format);
        }

        /// <summary>
        /// Loads the state of this instance from a SQLite database file.
        /// </summary>
        /// <param name="fileName">The name of the SQLite database file from which the state will be loaded.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool LoadFromSqliteFile(string? fileName)
        {
            if (fileName is null || fileName.Length == 0 || !File.Exists(fileName))
                return false;

            var connection = SqliteHelper.Instance.CreateConnection(fileName, SqliteOpenMode.ReadOnly);

            try
            {
                connection.Open();
                var result = LoadFromDatabase(connection);
                return result;
            }
            finally
            {
                connection.Close();
                SqliteConnection.ClearPool(connection);
                connection.Dispose();
            }
        }

        /// <summary>
        /// Saves the current state of this instance to a stream in SQLite format.
        /// This method uses a temporary SQLite database file to store the data and then copies it to the provided stream.
        /// </summary>
        /// <param name="stream">The output stream to which the SQLite data will be written.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool SaveToSqliteStream(Stream? stream)
        {
            if (stream is null)
                return false;

            var tempDatabasePath = PathUtils.GenTempFileName(".sqlite");
            var connection = SqliteHelper.Instance.CreateConnection(tempDatabasePath);
            connection.Open();
            var result = SaveToDatabase(connection);
            connection.Close();
            SqliteConnection.ClearPool(connection);
            connection.Dispose();

            if (!result)
            {
                if (File.Exists(tempDatabasePath))
                    File.Delete(tempDatabasePath);
                return false;
            }

            var tempFileStream = FileSystem.OpenRead(tempDatabasePath);
            tempFileStream.CopyTo(stream);
            tempFileStream.Close();
            tempFileStream.Dispose();
            File.Delete(tempDatabasePath);
            return true;
        }

        /// <summary>
        /// Saves the current state of this instance to a stream in the specified format.
        /// </summary>
        /// <param name="stream">The output stream to which the serialized data will be written.</param>
        /// <param name="format">The format in which to save the current state.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool SaveToStream(Stream? stream, SerializableSaveFormat format = SerializableSaveFormat.Json)
        {
            if (stream is null)
                return false;

            if (format == SerializableSaveFormat.Sqlite)
            {
                return SaveToSqliteStream(stream);
            }

            SaveToString(out var s, format);
            return StreamUtils.StringToStreamSafe(stream, s, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the state of this instance from a stream in the specified format.
        /// </summary>
        /// <param name="stream">The input stream containing the serialized data.</param>
        /// <param name="format">The format in which the data is serialized.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool LoadFromStream(Stream? stream, SerializableLoadFormat format = SerializableLoadFormat.Json)
        {
            if (stream is null)
                return false;
            var s = StreamUtils.StringFromStreamOrNull(stream, Encoding.UTF8);

            if (s == null)
                return false;

            return LoadFromString(s, format);
        }
    }
}
