using UnityEngine;

[System.Serializable]
public class EnemyData
{
    public string uniqueId;
    public float posX;
    public float posY;
    public float posZ;
    public float colorR;
    public float colorG;
    public float colorB;
    public float colorA;
    public int prefabIndex; // Добавляем поле для индекса префаба

    // Конструктор для создания новых данных
    public EnemyData(string id, Vector3 position, Color color, int prefabIdx = 0)
    {
        uniqueId = id;
        posX = position.x;
        posY = position.y;
        posZ = position.z;
        colorR = color.r;
        colorG = color.g;
        colorB = color.b;
        colorA = color.a;
        prefabIndex = prefabIdx;
    }

    // Свойство для получения позиции
    public Vector3 GetPosition()
    {
        return new Vector3(posX, posY, posZ);
    }

    // Свойство для получения цвета
    public Color savedColor
    {
        get { return new Color(colorR, colorG, colorB, colorA); }
        set
        {
            colorR = value.r;
            colorG = value.g;
            colorB = value.b;
            colorA = value.a;
        }
    }
}