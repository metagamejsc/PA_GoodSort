using UnityEngine;
using HAVIGAME;

[CreateAssetMenu(fileName = "ElementDatabase", menuName = "Database/ElementDatabase")]
public class ElementDatabase : Database<ElementDatabase, int, ElementData> {

    public override void Dispose() {
        foreach (var item in database) {
            item.Dispose();
        }

        base.Dispose();
    }
}
