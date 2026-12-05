namespace Esercitazione5.Es3;

public struct Vector3D {
    public float x;
    public float y;
    public float z;

    public Vector3D(float x, float y, float z) {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public static Vector3D operator +(Vector3D a, Vector3D b) {
        return new Vector3D(a.x + b.x, a.y + b.y, a.z + b.z);
    }

    public static Vector3D operator -(Vector3D a, Vector3D b) {
        return new Vector3D(a.x - b.x, a.y - b.y, a.z - b.z);
    }

    public static Vector3D operator /(Vector3D a, float f) {
        return new Vector3D(a.x / f, a.y / f, a.z / f);
    }

    public static Vector3D VettoreUnitarioX {
        get { return new Vector3D(1, 0, 0); }
    }

    public static Vector3D VettoreUnitarioY {
        get { return new Vector3D(0, 1, 0); }
    }

    public static Vector3D VettoreUnitarioZ {
        get { return new Vector3D(0, 0, 1); }
    }

    public float Norma() {
        return MathF.Sqrt(x * x + y * y + z * z);
    }

    public Vector3D Versore() {
        float norma = Norma();
        if (norma == 0) {
            return new Vector3D(0, 0, 0);
        }

        return this / norma;
    }

    public override string ToString() {
        return $"({x}, {y}, {z})";
    }
}