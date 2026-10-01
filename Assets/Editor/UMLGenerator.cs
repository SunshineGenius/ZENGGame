using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class UMLGenerator
{
    private const string OutputFolder = "Assets/UML";
    private const string OutputFile = "ZENGGame_Generated_ClassDiagram.puml";

    [MenuItem("Tools/ZENG Game/Generate UML Class Diagram")]
    public static void GenerateUML()
    {
        try
        {
            if (!Directory.Exists(OutputFolder))
            {
                Directory.CreateDirectory(OutputFolder);
            }

            string outputPath =
                Path.Combine(
                    OutputFolder,
                    OutputFile
                );

            Assembly[] assemblies =
                AppDomain.CurrentDomain
                    .GetAssemblies();

            List<Type> projectTypes =
                assemblies
                    .SelectMany(GetTypesSafe)
                    .Where(IsProjectType)
                    .OrderBy(t => t.Namespace)
                    .ThenBy(t => t.Name)
                    .ToList();

            StringBuilder uml =
                new StringBuilder();

            uml.AppendLine("@startuml");
            uml.AppendLine();
            uml.AppendLine("title ZENG Game - Generated Class Diagram");
            uml.AppendLine();
            uml.AppendLine("skinparam packageStyle rectangle");
            uml.AppendLine("skinparam classAttributeIconSize 0");
            uml.AppendLine("skinparam shadowing false");
            uml.AppendLine("hide empty members");
            uml.AppendLine();

            GeneratePackages(
                uml,
                projectTypes
            );

            GenerateInheritanceRelations(
                uml,
                projectTypes
            );

            GenerateInterfaceRelations(
                uml,
                projectTypes
            );

            GenerateFieldRelations(
                uml,
                projectTypes
            );

            uml.AppendLine();
            uml.AppendLine("@enduml");

            File.WriteAllText(
                outputPath,
                uml.ToString(),
                Encoding.UTF8
            );

            AssetDatabase.Refresh();

            Debug.Log(
                "UML generated successfully:\n" +
                outputPath
            );

            EditorUtility.DisplayDialog(
                "UML Generator",
                "UML generated successfully.\n\n" +
                outputPath,
                "OK"
            );
        }
        catch (Exception ex)
        {
            Debug.LogError(
                "UML generation failed:\n" +
                ex
            );
        }
    }


    private static IEnumerable<Type> GetTypesSafe(
        Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types
                .Where(t => t != null);
        }
        catch
        {
            return Array.Empty<Type>();
        }
    }


    private static bool IsProjectType(
        Type type)
    {
        if (type == null)
            return false;

        if (string.IsNullOrEmpty(
                type.Namespace))
            return false;

        return type.Namespace.StartsWith(
            "ZENGGame"
        );
    }


    private static void GeneratePackages(
        StringBuilder uml,
        List<Type> types)
    {
        var namespaceGroups =
            types
                .GroupBy(t => t.Namespace)
                .OrderBy(g => g.Key);

        foreach (var group in namespaceGroups)
        {
            string packageName =
                group.Key.Replace(
                    "ZENGGame.",
                    ""
                );

            if (group.Key == "ZENGGame")
            {
                packageName =
                    "Core";
            }

            uml.AppendLine(
                $"package \"{packageName}\" {{"
            );

            uml.AppendLine();

            foreach (Type type in group)
            {
                GenerateType(
                    uml,
                    type
                );
            }

            uml.AppendLine("}");
            uml.AppendLine();
        }
    }


    private static void GenerateType(
        StringBuilder uml,
        Type type)
    {
        string declaration;

        if (type.IsInterface)
        {
            declaration =
                $"interface {type.Name}";
        }
        else if (type.IsAbstract)
        {
            declaration =
                $"abstract class {type.Name}";
        }
        else
        {
            declaration =
                $"class {type.Name}";
        }

        uml.AppendLine(
            declaration + " {"
        );

        GenerateProperties(
            uml,
            type
        );

        GenerateFields(
            uml,
            type
        );

        GenerateMethods(
            uml,
            type
        );

        uml.AppendLine("}");
        uml.AppendLine();
    }


    private static void GenerateProperties(
        StringBuilder uml,
        Type type)
    {
        PropertyInfo[] properties =
            type.GetProperties(
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.DeclaredOnly
            );

        foreach (PropertyInfo property
                 in properties)
        {
            string propertyType =
                GetFriendlyTypeName(
                    property.PropertyType
                );

            uml.AppendLine(
                $"    +{property.Name} : {propertyType}"
            );
        }
    }


    private static void GenerateFields(
        StringBuilder uml,
        Type type)
    {
        FieldInfo[] fields =
            type.GetFields(
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.Instance |
                BindingFlags.DeclaredOnly
            );

        foreach (FieldInfo field in fields)
        {
            if (field.IsSpecialName)
                continue;

            // Skip compiler generated fields
            if (field.Name.Contains(
                    "k__BackingField"))
            {
                continue;
            }

            string visibility =
                GetFieldVisibility(
                    field
                );

            string fieldType =
                GetFriendlyTypeName(
                    field.FieldType
                );

            uml.AppendLine(
                $"    {visibility}{field.Name} : {fieldType}"
            );
        }
    }


    private static void GenerateMethods(
        StringBuilder uml,
        Type type)
    {
        MethodInfo[] methods =
            type.GetMethods(
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.Instance |
                BindingFlags.DeclaredOnly
            );

        foreach (MethodInfo method in methods)
        {
            if (method.IsSpecialName)
                continue;

            // Skip Unity internal message methods
            // if you do not want them shown,
            // add their names here.
            string visibility =
                GetMethodVisibility(
                    method
                );

            string parameters =
                string.Join(
                    ", ",
                    method.GetParameters()
                        .Select(
                            p =>
                                p.Name +
                                " : " +
                                GetFriendlyTypeName(
                                    p.ParameterType
                                )
                        )
                );

            string returnType =
                GetFriendlyTypeName(
                    method.ReturnType
                );

            uml.AppendLine(
                $"    {visibility}{method.Name}({parameters}) : {returnType}"
            );
        }
    }


    private static string GetFieldVisibility(
        FieldInfo field)
    {
        if (field.IsPublic)
            return "+";

        if (field.IsFamily)
            return "#";

        return "-";
    }


    private static string GetMethodVisibility(
        MethodInfo method)
    {
        if (method.IsPublic)
            return "+";

        if (method.IsFamily)
            return "#";

        return "-";
    }


    private static string GetFriendlyTypeName(
        Type type)
    {
        if (type == null)
            return "unknown";

        if (type == typeof(void))
            return "void";

        if (type == typeof(int))
            return "int";

        if (type == typeof(float))
            return "float";

        if (type == typeof(bool))
            return "bool";

        if (type == typeof(string))
            return "string";

        if (type == typeof(Vector3))
            return "Vector3";

        if (type == typeof(Transform))
            return "Transform";

        if (type == typeof(GameObject))
            return "GameObject";

        if (type.IsArray)
        {
            return
                GetFriendlyTypeName(
                    type.GetElementType()
                )
                + "[]";
        }

        if (type.IsGenericType)
        {
            string genericName =
                type.Name.Substring(
                    0,
                    type.Name.IndexOf('`')
                );

            string arguments =
                string.Join(
                    ", ",
                    type.GetGenericArguments()
                        .Select(
                            GetFriendlyTypeName
                        )
                );

            return
                genericName +
                "<" +
                arguments +
                ">";
        }

        return type.Name;
    }


    private static void GenerateInheritanceRelations(
        StringBuilder uml,
        List<Type> types)
    {
        uml.AppendLine();
        uml.AppendLine(
            "' ============================"
        );
        uml.AppendLine(
            "' INHERITANCE"
        );
        uml.AppendLine(
            "' ============================"
        );

        HashSet<Type> typeSet =
            new HashSet<Type>(
                types
            );

        foreach (Type type in types)
        {
            Type baseType =
                type.BaseType;

            if (baseType == null)
                continue;

            if (!typeSet.Contains(
                    baseType))
                continue;

            uml.AppendLine(
                $"{baseType.Name} <|-- {type.Name}"
            );
        }

        uml.AppendLine();
    }


    private static void GenerateInterfaceRelations(
        StringBuilder uml,
        List<Type> types)
    {
        uml.AppendLine();
        uml.AppendLine(
            "' ============================"
        );
        uml.AppendLine(
            "' INTERFACES"
        );
        uml.AppendLine(
            "' ============================"
        );

        HashSet<Type> typeSet =
            new HashSet<Type>(
                types
            );

        foreach (Type type in types)
        {
            if (type.IsInterface)
                continue;

            Type[] interfaces =
                type.GetInterfaces();

            foreach (Type interfaceType
                     in interfaces)
            {
                if (!typeSet.Contains(
                        interfaceType))
                {
                    continue;
                }

                uml.AppendLine(
                    $"{interfaceType.Name} <|.. {type.Name}"
                );
            }
        }

        uml.AppendLine();
    }


    private static void GenerateFieldRelations(
        StringBuilder uml,
        List<Type> types)
    {
        uml.AppendLine();
        uml.AppendLine(
            "' ============================"
        );
        uml.AppendLine(
            "' REFERENCES"
        );
        uml.AppendLine(
            "' ============================"
        );

        HashSet<Type> typeSet =
            new HashSet<Type>(
                types
            );

        HashSet<string> relations =
            new HashSet<string>();

        foreach (Type type in types)
        {
            FieldInfo[] fields =
                type.GetFields(
                    BindingFlags.Public |
                    BindingFlags.NonPublic |
                    BindingFlags.Instance |
                    BindingFlags.DeclaredOnly
                );

            foreach (FieldInfo field
                     in fields)
            {
                Type referencedType =
                    GetReferencedType(
                        field.FieldType
                    );

                if (referencedType == null)
                    continue;

                if (!typeSet.Contains(
                        referencedType))
                {
                    continue;
                }

                if (referencedType == type)
                    continue;

                string relation =
                    $"{type.Name} --> {referencedType.Name}";

                if (relations.Add(
                        relation))
                {
                    uml.AppendLine(
                        relation
                    );
                }
            }
        }

        uml.AppendLine();
    }


    private static Type GetReferencedType(
        Type type)
    {
        if (type == null)
            return null;

        if (type.IsArray)
        {
            return type.GetElementType();
        }

        if (type.IsGenericType)
        {
            Type[] genericArguments =
                type.GetGenericArguments();

            if (genericArguments.Length > 0)
            {
                return genericArguments[0];
            }
        }

        return type;
    }
}