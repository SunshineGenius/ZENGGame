using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace ZENGGame.EditorTools
{
    public sealed class ZengUmlGeneratorWindow : EditorWindow
    {
        private const string JarPreference = "ZENGGame.PlantUmlJar";
        private string plantUmlJar;

        [MenuItem("Tools/ZENG Game/UML Generator")]
        public static void Open()
        {
            GetWindow<ZengUmlGeneratorWindow>("ZENG UML");
        }

        private void OnEnable()
        {
            plantUmlJar = EditorPrefs.GetString(JarPreference, string.Empty);
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("ZENG Game UML Generator", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Generate scans compiled ZENGGame classes and creates UML/GeneratedClassDiagram.puml. " +
                "Render requires Java and plantuml.jar, and exports SVG files for the thesis.",
                MessageType.Info);

            if (GUILayout.Button("1. Generate class diagram (.puml)", GUILayout.Height(32f)))
                GenerateClassDiagram();

            EditorGUILayout.Space(8f);
            EditorGUILayout.BeginHorizontal();
            plantUmlJar = EditorGUILayout.TextField("plantuml.jar", plantUmlJar);
            if (GUILayout.Button("Browse", GUILayout.Width(70f)))
            {
                string selected = EditorUtility.OpenFilePanel("Select plantuml.jar", string.Empty, "jar");
                if (!string.IsNullOrEmpty(selected))
                {
                    plantUmlJar = selected;
                    EditorPrefs.SetString(JarPreference, selected);
                }
            }
            EditorGUILayout.EndHorizontal();

            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(plantUmlJar)))
            {
                if (GUILayout.Button("2. Render every .puml to SVG", GUILayout.Height(32f)))
                    RenderAll();
            }

            if (GUILayout.Button("Open UML folder"))
            {
                Directory.CreateDirectory(UmlDirectory);
                EditorUtility.RevealInFinder(UmlDirectory);
            }
        }

        private static string ProjectRoot
        {
            get { return Directory.GetParent(Application.dataPath).FullName; }
        }

        private static string UmlDirectory
        {
            get { return Path.Combine(ProjectRoot, "UML"); }
        }

        private static void GenerateClassDiagram()
        {
            Type[] types = AppDomain.CurrentDomain.GetAssemblies()
                .Where(assembly => !assembly.IsDynamic)
                .SelectMany(GetLoadableTypes)
                .Where(type => type.Namespace != null
                               && type.Namespace.StartsWith("ZENGGame", StringComparison.Ordinal)
                               && !type.Namespace.StartsWith("ZENGGame.EditorTools", StringComparison.Ordinal)
                               && !type.IsNestedPrivate
                               && !type.Name.StartsWith("<", StringComparison.Ordinal))
                .OrderBy(type => type.Namespace)
                .ThenBy(type => type.Name)
                .ToArray();

            HashSet<Type> projectTypes = new HashSet<Type>(types);
            StringBuilder uml = new StringBuilder();
            uml.AppendLine("@startuml GeneratedClassDiagram");
            uml.AppendLine("title ZENG Game - Generated Class Diagram");
            uml.AppendLine("skinparam classAttributeIconSize 0");
            uml.AppendLine("skinparam linetype ortho");
            uml.AppendLine("hide empty members");
            uml.AppendLine("left to right direction");
            uml.AppendLine();

            foreach (IGrouping<string, Type> group in types.GroupBy(type => type.Namespace))
            {
                uml.AppendLine("package \"" + group.Key + "\" {");
                foreach (Type type in group) AppendType(uml, type);
                uml.AppendLine("}");
            }

            uml.AppendLine();
            HashSet<string> relations = new HashSet<string>();
            foreach (Type type in types)
            {
                if (type.BaseType != null && projectTypes.Contains(type.BaseType))
                    relations.Add(Id(type.BaseType) + " <|-- " + Id(type));

                foreach (Type implemented in type.GetInterfaces().Where(projectTypes.Contains))
                    relations.Add(Id(implemented) + " <|.. " + Id(type));

                IEnumerable<Type> memberTypes = type
                    .GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
                    .Select(field => ElementType(field.FieldType))
                    .Concat(type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
                        .Select(property => ElementType(property.PropertyType)));

                foreach (Type memberType in memberTypes.Where(projectTypes.Contains).Distinct())
                {
                    if (memberType != type) relations.Add(Id(type) + " --> " + Id(memberType));
                }
            }

            foreach (string relation in relations.OrderBy(value => value)) uml.AppendLine(relation);
            uml.AppendLine("@enduml");

            Directory.CreateDirectory(UmlDirectory);
            string output = Path.Combine(UmlDirectory, "GeneratedClassDiagram.puml");
            File.WriteAllText(output, uml.ToString(), new UTF8Encoding(false));
            AssetDatabase.Refresh();
            Debug.Log("Generated UML source: " + output);
            EditorUtility.DisplayDialog("ZENG UML", "Generated:\n" + output, "OK");
        }

        private static void AppendType(StringBuilder uml, Type type)
        {
            string keyword = type.IsInterface ? "interface" : type.IsEnum ? "enum" : type.IsAbstract ? "abstract class" : "class";
            uml.AppendLine("  " + keyword + " \"" + FriendlyName(type) + "\" as " + Id(type) + " {");

            foreach (PropertyInfo property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly).Take(10))
                uml.AppendLine("    +" + property.Name + " : " + FriendlyName(property.PropertyType));

            foreach (MethodInfo method in type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                         .Where(method => !method.IsSpecialName).Take(12))
                uml.AppendLine("    +" + method.Name + "() : " + FriendlyName(method.ReturnType));

            uml.AppendLine("  }");
        }

        private void RenderAll()
        {
            if (!File.Exists(plantUmlJar))
            {
                EditorUtility.DisplayDialog("ZENG UML", "plantuml.jar was not found.", "OK");
                return;
            }

            Directory.CreateDirectory(UmlDirectory);
            string[] files = Directory.GetFiles(UmlDirectory, "*.puml", SearchOption.TopDirectoryOnly);
            if (files.Length == 0)
            {
                EditorUtility.DisplayDialog("ZENG UML", "No .puml files exist. Generate one first.", "OK");
                return;
            }

            try
            {
                foreach (string file in files)
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo
                    {
                        FileName = "java",
                        Arguments = "-jar " + Quote(plantUmlJar) + " -charset UTF-8 -tsvg " + Quote(file),
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardError = true
                    };

                    using (Process process = Process.Start(startInfo))
                    {
                        process.WaitForExit(60000);
                        string error = process.StandardError.ReadToEnd();
                        if (process.ExitCode != 0) throw new InvalidOperationException(error);
                    }
                }

                AssetDatabase.Refresh();
                EditorUtility.DisplayDialog("ZENG UML", "SVG diagrams were exported to:\n" + UmlDirectory, "OK");
                EditorUtility.RevealInFinder(UmlDirectory);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorUtility.DisplayDialog("ZENG UML", "Render failed. Confirm that Java works and the selected JAR is PlantUML.\n\n" + exception.Message, "OK");
            }
        }

        private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
        {
            try { return assembly.GetTypes(); }
            catch (ReflectionTypeLoadException exception) { return exception.Types.Where(type => type != null); }
        }

        private static Type ElementType(Type type)
        {
            if (type.IsArray) return type.GetElementType();
            if (type.IsGenericType) return type.GetGenericArguments().FirstOrDefault() ?? type;
            return type;
        }

        private static string FriendlyName(Type type)
        {
            if (type == typeof(void)) return "void";
            if (type.IsArray) return FriendlyName(type.GetElementType()) + "[]";
            if (!type.IsGenericType) return type.Name;
            string name = type.Name.Split('`')[0];
            return name + "<" + string.Join(", ", type.GetGenericArguments().Select(FriendlyName)) + ">";
        }

        private static string Id(Type type)
        {
            return (type.FullName ?? type.Name).Replace('.', '_').Replace('+', '_').Split('`')[0];
        }

        private static string Quote(string value)
        {
            return "\"" + value.Replace("\"", "\\\"") + "\"";
        }
    }
}
