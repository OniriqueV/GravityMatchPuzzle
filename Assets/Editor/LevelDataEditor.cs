using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(LevelData))]
public class LevelDataEditor : Editor
{
    void OnSceneGUI()
    {
        LevelData level = (LevelData)target;
        if (level.obstacles == null) return;

        for (int i = 0; i < level.obstacles.Length; i++)
        {
            ObstaclePlacement op = level.obstacles[i];
            if (op == null) continue;

            // Vẽ handle có thể kéo thả trong Scene view
            EditorGUI.BeginChangeCheck();

            Vector3 newPos = Handles.PositionHandle(
                new Vector3(op.position.x, op.position.y, 0),
                Quaternion.identity
            );

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(level, "Move Obstacle");
                op.position = new Vector2(newPos.x, newPos.y);
                EditorUtility.SetDirty(level);
            }

            // Vẽ label tên vật cản
            string label = op.prefab != null ? op.prefab.name : "Obstacle " + i;
            Handles.Label(
                new Vector3(op.position.x, op.position.y + 0.4f, 0),
                label
            );

            // Vẽ hình chữ nhật preview kích thước vật cản
            Vector2 size = op.scale != Vector2.zero ? op.scale : Vector2.one;
            Handles.DrawWireCube(
                new Vector3(op.position.x, op.position.y, 0),
                new Vector3(size.x, size.y, 0)
            );
        }
    }
}