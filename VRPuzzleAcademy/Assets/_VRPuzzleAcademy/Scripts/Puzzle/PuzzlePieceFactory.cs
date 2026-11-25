using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace VRPuzzleAcademy.Puzzle
{
    public static class PuzzlePieceFactory
    {
        public const float Side = 0.16f;
        private static readonly Vector3[] FaceNormals =
            { Vector3.up, Vector3.down, Vector3.right, Vector3.left, Vector3.forward, Vector3.back };
        private static readonly Vector3[] FaceRights =
            { Vector3.right, Vector3.right, Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
        private static readonly Vector3[] FaceUps =
            { Vector3.forward, Vector3.back, Vector3.up, Vector3.up, Vector3.up, Vector3.up };
        private static readonly Color[] SideColors =
            { new Color(.9f,.3f,.24f), new Color(.28f,.55f,.95f), new Color(.32f,.75f,.42f),
              new Color(.98f,.6f,.18f), new Color(.67f,.4f,.85f), new Color(.19f,.7f,.72f) };
        private static Material[] sideMaterials;
        private static readonly Dictionary<Texture2D, Material> AtlasMaterials = new Dictionary<Texture2D, Material>();

        public static Vector3 FaceNormal(int index) => FaceNormals[index];
        public static Vector3 FaceUp(int index) => FaceUps[index];

        public static PuzzlePiece Create(string id, Vector3 position, Transform parent = null,
            bool grabbable = true)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = $"Pieza {id}";
            cube.transform.SetParent(parent, false);
            cube.transform.position = position;
            cube.transform.localScale = Vector3.one * Side;
            var body = cube.AddComponent<Rigidbody>();
            body.mass = 0.25f;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.linearDamping = 2f;
            body.angularDamping = 3f;
            var grab = cube.AddComponent<XRGrabInteractable>();
            grab.movementType = XRBaseInteractable.MovementType.Kinematic;
            grab.useDynamicAttach = true;
            grab.throwOnDetach = false;
            grab.interactionLayers = 1;
            var piece = cube.AddComponent<PuzzlePiece>();
            piece.Initialize(id);
            piece.SetGrabbable(grabbable);
            return piece;
        }

        public static PuzzlePiece Create(PuzzlePieceDefinition definition, Texture2D atlas,
            Vector3 position, Transform parent = null)
        {
            var piece = Create(definition.id, position, parent);
            var tile = new Rect(definition.slot % 3 / 3f, (1 - definition.slot / 3) / 2f,
                1f / 3f, .5f);
            ConfigureImage(piece, definition, atlas, tile);
            return piece;
        }

        public static PuzzlePiece Create(PuzzlePieceDefinition definition, Texture2D atlas,
            PuzzleGridCell cell, PuzzleGridLayout layout, Vector3 position, Transform parent,
            bool grabbable)
        {
            var piece = Create(definition.id, position, parent, grabbable);
            ConfigureImage(piece, definition, atlas, cell.UvRect(layout.Columns, layout.Rows));
            return piece;
        }

        private static void ConfigureImage(PuzzlePiece piece, PuzzlePieceDefinition definition,
            Texture2D atlas, Rect tile)
        {
            var mesh = CreateFaceMesh(tile, definition.face);
            piece.GetComponent<MeshFilter>().sharedMesh = mesh;
            var materials = new Material[6];
            for (var face = 0; face < 6; face++)
                materials[face] = face == definition.face ? GetAtlasMaterial(atlas) : GetSideMaterials()[face];
            piece.GetComponent<MeshRenderer>().sharedMaterials = materials;
            piece.CorrectSlot = definition.slot;
            piece.CorrectFace = definition.face;
            piece.CorrectTurn = definition.turn;
        }

        private static Mesh CreateFaceMesh(Rect tile, int imageFace)
        {
            var vertices = new Vector3[24];
            var normals = new Vector3[24];
            var uv = new Vector2[24];
            var mesh = new Mesh { name = "Cubo fragmento" };
            for (var face = 0; face < 6; face++)
            {
                var n = FaceNormals[face] * .5f;
                var u = FaceRights[face] * .5f;
                var v = FaceUps[face] * .5f;
                var offset = face * 4;
                vertices[offset] = n - u - v;
                vertices[offset + 1] = n + u - v;
                vertices[offset + 2] = n + u + v;
                vertices[offset + 3] = n - u + v;
                for (var i = 0; i < 4; i++) normals[offset + i] = FaceNormals[face];
                var minX = face == imageFace ? tile.xMin : 0f;
                var minY = face == imageFace ? tile.yMin : 0f;
                var maxX = face == imageFace ? tile.xMax : 1f;
                var maxY = face == imageFace ? tile.yMax : 1f;
                uv[offset] = new Vector2(minX, minY);
                uv[offset + 1] = new Vector2(maxX, minY);
                uv[offset + 2] = new Vector2(maxX, maxY);
                uv[offset + 3] = new Vector2(minX, maxY);
            }
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.subMeshCount = 6;
            for (var face = 0; face < 6; face++)
            {
                var i = face * 4;
                mesh.SetTriangles(new[] { i, i + 2, i + 1, i, i + 3, i + 2 }, face);
            }
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Material GetAtlasMaterial(Texture2D atlas)
        {
            if (AtlasMaterials.TryGetValue(atlas, out var material)) return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            material.name = "Ilustración del puzzle";
            material.SetTexture("_BaseMap", atlas);
            AtlasMaterials.Add(atlas, material);
            return material;
        }

        private static Material[] GetSideMaterials()
        {
            if (sideMaterials != null) return sideMaterials;
            sideMaterials = new Material[6];
            for (var face = 0; face < 6; face++)
            {
                var material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                material.name = $"Cara lateral {face}";
                material.SetColor("_BaseColor", SideColors[face]);
                sideMaterials[face] = material;
            }
            return sideMaterials;
        }

        public static void ReleaseAtlas(Texture2D atlas)
        {
            if (atlas == null || !AtlasMaterials.TryGetValue(atlas, out var material)) return;
            AtlasMaterials.Remove(atlas);
            if (Application.isPlaying)
            {
                Object.Destroy(material);
                Object.Destroy(atlas);
            }
            else
            {
                Object.DestroyImmediate(material);
                Object.DestroyImmediate(atlas);
            }
        }
    }
}
