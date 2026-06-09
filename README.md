# Examen - Create a Balanced Primitive Structure
**Asignatura:** Proyecto de Desarrollo para Dispositivos Móviles  
**Alumno:** Erik Alejandro Loera Jr  

---

## Descripción del proyecto
Este proyecto consiste en el diseño, desarrollo e implementación de una escultura digital tridimensional interactiva dentro del motor de desarrollo Unity (versión 2022/2023). El núcleo del proyecto radica en la construcción de una estructura vertical asimétrica utilizando exclusivamente geometría primitiva básica. El sistema desafía las leyes físicas del motor mediante un diseño top-down donde el centro de masa general de la estructura se desplaza progresivamente hacia los componentes más altos y delgados, obligando a una correcta distribución y balanceo de pesos para evitar el colapso inmediato al iniciar la simulación en tiempo de ejecución.

---

## Objetivos
* **Dominio del Entorno 3D:** Desarrollar habilidades avanzadas de navegación, escalado, rotación y traslación de objetos tridimensionales en los ejes X, Y y Z dentro de la vista de escena de Unity.
* **Simulación Física en Tiempo Real:** Configurar y sincronizar de manera correcta las matrices de colisión y el motor físico (PhysX) mediante componentes nativos.
* **Control Lógico y Control de Versiones:** Implementar una metodología síncrona de desarrollo dividida en ramas de Git, documentando progresivamente el avance, y programar scripts en C# que validen condiciones de estado (Victoria/Derrota) y sistemas de audio dual (música de fondo y efectos dinámicos).

---

## Primitivas utilizadas
Para la construcción de la escultura digital se utilizaron los siguientes GameObjects primitivos:
* **Plano (Plane):** Utilizado como la cimentación base y límite físico absoluto del suelo del escenario (coordenadas de origen 0,0,0).
* **Cubos (Cube):** Implementados de manera robusta en los niveles inferiores y medios para fungir como el soporte y anclaje de masa pesada de la estructura.
* **Esferas (Sphere):** Posicionadas de forma estratégica en las uniones periféricas para generar puntos de apoyo y transferencia de torque asimétrico.
* **Cilindros (Cylinder):** Modificados en sus propiedades de escala para actuar como pilares delgados en la cúspide de la torre, siendo los elementos críticos de balanceo y monitoreo de la escena.

---

## Componentes físicos aplicados
Cada primitiva integrada en el entorno (a excepción del plano base) cuenta con los siguientes componentes de hardware virtual:
* **Rigidbody (Cálculo de Masas):** Habilita la interacción dinámica de fuerzas. Se configuraron con la bandera `Use Gravity` activada para someter a los objetos a una aceleración de caída libre y fuerza de gravedad en el eje Y.
* **Colliders (Mallas de Impacto):** Componentes nativos (`Box Collider`, `Sphere Collider` y `Capsule/Mesh Collider`) que delimitan las fronteras tangibles de cada figura, calculando los puntos de contacto geométricos, la fricción estática y el rebote físico entre las piezas de la torre.

---

## Explicación del equilibrio
El equilibrio de la escultura digital se basa en el principio físico de **estabilidad estática y balance de momentos**. Al colocar los bloques inferiores fijos sobre el plano, se crea una base de soporte amplia. A medida que la estructura se eleva, los cubos y esferas se alternan en ángulos contrapuestos, provocando que los vectores de fuerza individuales se cancelen mutuamente (Suma de fuerzas y torques igual a cero). Los cilindros delgados de la parte superior actúan como péndulos invertidos; su peso está milimétricamente alineado con el centro de gravedad del núcleo de la torre, permitiendo que la fricción del colisionador disipe las micro-oscilaciones iniciales generadas por la gravedad al dar Play, logrando que la torre permanezca invicta.

---

## Problemas encontrados
1. **Conflicto de Control de Versiones (Error Fatal de Git):** Durante el desarrollo en la terminal, se presentó un error de permisos denegados (`Permission denied / unable to index file`) originado por archivos de caché mutables dentro del directorio oculto `.vs/` de Visual Studio, lo cual congelaba el indexado y bloqueaba los commits.
2. **Activación Prematura del Audio de Pérdida:** Al implementar la lógica de choque inicial, el detector de colisiones disparaba el efecto de sonido de derrota en el primer segundo del juego, debido a que los cubos de la cimentación rozaban el plano base al asentarse por efecto de la gravedad, interpretando esto falsamente como un colapso.

---

## Soluciones aplicadas
1. **Aislamiento de Archivos Temporales en Git:** Se procedió a cerrar por completo el entorno de desarrollo integrado de Visual Studio para liberar los bloqueos de lectura de la memoria RAM. Posteriormente, se modificó el archivo de configuración `.gitignore` en la raíz del proyecto agregando de forma estricta la regla `.vs/`, logrando que Git ignore con éxito esos flujos de datos basura y permitiendo commits limpios de ahí en adelante.
2. **Discriminación por Etiquetas (Tags):** Se reestructuró el script de C# `DetectorCaida.cs` en el plano agregando una condicional estricta mediante el método `collision.gameObject.CompareTag("Cilindro")`. Previamente, en el Inspector de Unity, se creó y asignó el Tag exclusivo `Cilindro` a los componentes críticos de la cúspide. Gracias a este filtrado lógico, el sistema ignora los asentamientos normales de las cajas base y solo ejecuta la pista de audio de fracaso si uno de los cilindros superiores pierde el equilibrio real y golpea el suelo.