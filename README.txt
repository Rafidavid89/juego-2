Mini Juego 3D en Unity - Scripts

Archivos incluidos:
- PlayerMovement.cs
- CameraFollow.cs
- CollectItem.cs
- ScoreManager.cs
- EnemyAI.cs
- GameManager.cs

Instrucciones rápidas:
1. Crea un nuevo proyecto 3D en Unity.
2. Copia estos archivos dentro de Assets/Scripts.
3. En la escena:
   - Crea un Plane como suelo.
   - Crea una Capsule -> renombrar a Player.
     - Añade Rigidbody (freeze rotation), Capsule Collider, Tag "Player".
     - Asigna PlayerMovement.cs al Player.
   - Crea 1 o más Spheres -> objetos recolectables.
     - Marca su Collider como "Is Trigger" y asigna CollectItem.cs.
   - Crea 1 o más Enemies (Cube o Capsule).
     - Añade Rigidbody (freeze rotation), Collider, Tag "Enemy".
     - Asigna EnemyAI.cs y referencia al Player en el inspector.
   - Main Camera: añade CameraFollow.cs y referencia al Player.
   - Canvas -> Text (UI): asigna a ScoreManager.scoreText.
   - GameManager: objeto vacío con GameManager.cs; asigna panel GameOver.

Si quieres, puedo generar también un paquete .unitypackage (pero necesitarás subirlo a Unity).