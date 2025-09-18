using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_
{
    public sealed class Subject : ICloneable, IComparable<Subject>
    {
        public int Id { get; }
        public string Name { get; set; }
        public string? Instructor { get; set; }
        public string? Description { get; set; }

        public Subject() : this(0, "Unknown", null, null) { }
        public Subject(int id, string name) : this(id, name, null, null) { }
        public Subject(int id, string name, string? instructor) : this(id, name, instructor, null) { }
        public Subject(int id, string name, string? instructor, string? description)
        {
            Id = id;
            Name = name;
            Instructor = instructor;
            Description = description;
        }

        public object Clone() => new Subject(Id, Name, Instructor, Description);

        public int CompareTo(Subject? other) => other is null ? 1 : string.Compare(Name, other.Name, StringComparison.Ordinal);

        public override string ToString()
            => $"{Name} (#{Id}){(Instructor is null ? "" : $" - {Instructor}")}{(string.IsNullOrWhiteSpace(Description) ? "" : $" | {Description}")}";

        public override bool Equals(object? obj) => obj is Subject s && s.Id == Id && string.Equals(s.Name, Name, StringComparison.Ordinal);
        public override int GetHashCode() => HashCode.Combine(Id, Name?.GetHashCode() ?? 0);
    }
}
