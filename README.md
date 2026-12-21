Actividad 3 - Set-up base Ganga's Pizzeria

Prototipo para el juego Ganga's Pizzeria. El juego consiste en hacer pizzas completando la comanda mientras el usuario sufre adversidades que entorpecen su juego, entre ellas apagones y ratas.

Proyecto para la asignatura Entornos de Realidad Virtual en CITM (UPC).
Basado XR-Interaction-Toolkit-Examples, implementa las siguientes funcionalidades de Interaction Toolkit:

-Grab y distance grab
-Socked
-Locomotion
-Rigidbody

Funcionalidades adicionales:

-Spawner de ratas
-Spawner de ingredientes
-Sistema de entrega de comandas
-Apagón 

El proyecto está desarrollado específicamente para las Meta Quest 3 Headsets.

Requisitos

Requisito		 Versión

Unidad					6000.4.9f1 (Unity 6.4)
Soporte de compilación de Android	Incluido en Unity (Android Build Support)
Meta XR SDK				209.0

Dispositivo
Meta Quest 3 Headsets.

Cómo usarlo

Instalar la APK en un dispositivo headset de Meta Quest 3
Para moverse por el espacio VR usar los controladores, también puedes moverte en el mundo físico
Para jugar e interactuar con el entorno se deben usar los controles de los mandos físicos
Para hacer Grab usar el botón Index trigger de los mandos 
Al acercar los objetos a su lugar correcto se hará el Socked 
La comanda a realizar aparece en una pantalla con el ingrediente y el número de ingredientes
Coger los ingredientes que aparecen en la pantalla y colocarlos en la masa
Cuando se apaguen las luces pulsar el botón rojo de fusibles
Si aparece una rata hacer grab y tirarla por la ventana
Al finalizar la pizza entregar en la ventana

La APK actual es un setup base, las formas de los elementos son orientativas, los modelos finales tendrán un acabado más completo.




Funcionalidades

Grab and distance grab
Esta función permite agarrar los diferentes elementos de la escena mediante los mandos de las Meta Quest 3. Entre estos están los distintos ingredientes que se pueden colocar sobre la pizza, la propia pizza, y las ratas que aparecen durante la partida por el espacio.  

Socked
Esta función permite colocar los ingredientes de la pizza sobre esta en una posición determinada, de forma que se quedan pegados a ella. También permite pegar la pizza a la mesa de trabajo y el horno, para evitar que se caiga y que así sea más fácil de manipular. 

Locomotion
Funcionalidad que permite al usuario moverse por la escena haciendo uso de los controladores de las Meta Quest 3.

Rigidbody
La función de rigidbody es la que da físicas reales a los objetos y elementos de la escena, haciendo que al soltar los ingredientes u otros objetos estos se caigan por la gravedad y que las ratas también puedan caerse de la mesa y moverse por el espacio de forma realista. 

Spawner de ratas
En intervalos de tiempo de entre 30 y 60 segundos, pueden aparecer de diferentes puntos del espacio ratas que el usuario tiene que coger con los mandos y tirar por la ventana para que desaparezcan. 

Spawner de ingredientes
Los ingredientes se regeneran de manera automática al coger uno. Si el jugador coge un ingrediente y lo deja en otro lugar, un nuevo ingrediente aparece, y el antiguo permanece en el mundo.

Sistema de entrega de comandas
Script linkeado con un socked en la zona de entrega que lee los tags de los elementos entregados y lo compara con la comanda activada para determinar si es correcta o no. Si es correcta da feedback visual con confetis, y la pizza desaparece. Si no es correcta la pizza no se puede entregar.

Apagón
En intervalos randomizados de tiempo las luces se atenúan dificultando la visión del jugador. La luz permanecerá atenuada hasta pulsar el botón rojo de los fusibles.

Linterna
Funcionalidad para resolver la dificultad de visión del jugador durante el Apagón. Mediante dos botones del mando físico el jugador podrá encenderla o apagarla.


Equipo de proyecto:

| Helena Calvo | Maxi Pantoja | Laia Espluga | Ariana García | Ana Guerrero |
