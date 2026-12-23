using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ProjectileModule), true)]
public class ProjectileModuleDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        string typeName = property.managedReferenceValue != null
            ? ObjectNames.NicifyVariableName(property.managedReferenceValue.GetType().Name)
            : "None (Select Module)";

        Rect buttonRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        if (GUI.Button(buttonRect, typeName, EditorStyles.popup))
        {
            ShowTypeMenu(property);
        }

        if (property.managedReferenceValue != null)
        {
            Rect fieldRect = new Rect(
                position.x,
                position.y + EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing,
                position.width,
                position.height - EditorGUIUtility.singleLineHeight - EditorGUIUtility.standardVerticalSpacing);

            EditorGUI.PropertyField(fieldRect, property, GUIContent.none, true);
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float height = EditorGUIUtility.singleLineHeight;

        if (property.managedReferenceValue != null)
        {
            height += EditorGUI.GetPropertyHeight(property, true) + EditorGUIUtility.standardVerticalSpacing;
        }

        return height;
    }

    private void ShowTypeMenu(SerializedProperty property)
    {
        GenericMenu menu = new GenericMenu();

        menu.AddItem(new GUIContent("None (Clear)"), property.managedReferenceValue == null, () =>
        {
            property.serializedObject.Update();
            property.managedReferenceValue = null;
            property.serializedObject.ApplyModifiedProperties();
        });

        menu.AddSeparator("");

        var types = TypeCache.GetTypesDerivedFrom<ProjectileModule>()
            .Where(t => !t.IsAbstract && !t.IsInterface);

        foreach (Type type in types)
        {
            string niceName = ObjectNames.NicifyVariableName(type.Name);
            bool isSelected = property.managedReferenceValue != null && property.managedReferenceValue.GetType() == type;

            menu.AddItem(new GUIContent(niceName), isSelected, () =>
            {
                property.serializedObject.Update();
                property.managedReferenceValue = Activator.CreateInstance(type);
                property.serializedObject.ApplyModifiedProperties();
            });
        }

        menu.ShowAsContext();
    }
}
