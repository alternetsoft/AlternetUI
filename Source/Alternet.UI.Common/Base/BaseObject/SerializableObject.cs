using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a delegate that retrieves the value of a field from an instance of an object.
    /// </summary>
    /// <param name="instance">The instance of the object from which to retrieve the field value.</param>
    /// <returns>The value of the field.</returns>
    public delegate object? InstanceFieldGetter(object instance);

    /// <summary>
    /// Represents a delegate that sets the value of a field on an instance of an object.
    /// </summary>
    /// <param name="instance">The instance of the object on which to set the field value.</param>
    /// <param name="value">The value to set for the field.</param>
    public delegate void InstanceFieldSetter(object instance, object? value);

    /// <summary>
    /// Represents the definition of an object field, including its name, type, and getter/setter delegates.
    /// </summary>
    public record InstanceFieldDescriptor
    {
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
            Type = type;
            GetValue = getValue;
            SetValue = setValue;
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
        public required Type Type { get; set; }

        /// <summary>
        /// Gets or sets the delegate that retrieves the value of the field from an instance of the object.
        /// </summary>
        public required InstanceFieldGetter GetValue { get; set; }

        /// <summary>
        /// Gets or sets the delegate that retrieves the default value of the field.
        /// </summary>
        public InstanceFieldGetter? GetDefaultValue { get; set; }

        /// <summary>
        /// Gets or sets the delegate that sets the value of the field on an instance of the object.
        /// </summary>
        public InstanceFieldSetter? SetValue { get; set; }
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
        public virtual ISerializableObjectManager? SerializableObjectManager { get;set; }

        /// <summary>
        /// Gets a read-only list of <see cref="InstanceFieldDescriptor"/> instances
        /// that describe the fields of this object.
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<InstanceFieldDescriptor>? GetFieldDescriptors(FieldDescriptorContext context) => null;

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
                result |= propertyBag.FromInstance(this, descriptor, prefix);
            }

            return result;
        }


        /// <inheritdoc/>
        public virtual bool LoadFrom(ISerializableObjectContext? context)
        {
            var descriptorContext = new FieldDescriptorContext(FieldDescriptorPurpose.Deserialization);
            var descriptors = GetFieldDescriptors(descriptorContext);
            if (descriptors == null)
                return false;
            return LoadFrom(context, descriptors);
        }

        /// <inheritdoc/>
        public virtual bool SaveTo(ISerializableObjectContext? context)
        {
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
        public virtual bool LoadFromString(string s, SerializableLoadFormat format = SerializableLoadFormat.Json)
        {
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
        /// <see cref="FileSystem.Create(string)"/> is used to create the file.
        /// </summary>
        /// <param name="fileName">The name of the file to which the state will be saved.</param>
        /// <param name="format">The format in which to save the current state.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool SaveToFile(string fileName, SerializableSaveFormat format = SerializableSaveFormat.Json)
        {
            using var fileStream = FileSystem.Create(fileName);
            return SaveToStream(fileStream, format);
        }

        /// <summary>
        /// Loads the state of this instance from a file in the specified format.
        /// <see cref="FileSystem.OpenRead(string)"/> is used to open the file.
        /// </summary>
        /// <param name="fileName">The name of the file from which the state will be loaded.</param>
        /// <param name="format">The format in which the state is represented.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool LoadFromFile(string fileName, SerializableLoadFormat format = SerializableLoadFormat.Json)
        {
            using var fileStream = FileSystem.OpenRead(fileName);
            return LoadFromStream(fileStream, format);
        }

        /// <summary>
        /// Saves the current state of this instance to a stream in the specified format.
        /// </summary>
        /// <param name="stream">The output stream to which the serialized data will be written.</param>
        /// <param name="format">The format in which to save the current state.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool SaveToStream(Stream stream, SerializableSaveFormat format = SerializableSaveFormat.Json)
        {
            SaveToString(out var s, format);
            return StreamUtils.StringToStreamSafe(stream, s, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the state of this instance from a stream in the specified format.
        /// </summary>
        /// <param name="stream">The input stream containing the serialized data.</param>
        /// <param name="format">The format in which the data is serialized.</param>
        /// <returns>True if the operation was successful; otherwise, false.</returns>
        public virtual bool LoadFromStream(Stream stream, SerializableLoadFormat format = SerializableLoadFormat.Json)
        {
            var s = StreamUtils.StringFromStreamOrNull(stream, Encoding.UTF8);

            if (s == null)
                return false;

            return LoadFromString(s, format);
        }
    }
}
