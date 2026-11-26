# Narrativa por niveles — La historia de Adán

> Documento de diseño narrativo para la adaptación de los **9 niveles** del juego.
> Integra el trasfondo de Adán, la voz guía (conciencia / figura protectora), la progresión sensorial y el mensaje central de resistencia y ganas de vivir.

---

## 1. Premisa General y Concepto Narrativo

### El Viaje de Adán

El juego representa el viaje introspectivo de **Adán**, un hombre que intentó acabar con su vida saltando de un edificio. Tras sobrevivir al impacto, se encuentra en un estado liminal entre la vida y la muerte. El jugador encarna a su **conciencia** (con una presencia cálida, protectora y compasiva) que recorre los parajes de su mente recuperando recuerdos fragmentados para reconstruir quién es y qué le da sentido a la vida.

### Trasfondo del Personaje

* **Origen:** Creció en el campo junto a su madre y cuatro hermanos. Tuvo un padre abusivo que terminó abandonando el hogar.
* **Sin Infancia:** No tuvo una niñez normal por las responsabilidades de ayudar en el hogar desde muy pequeño.
* **Refugios:** Las estrellas y el río/cascada cerca de su casa representaban su único refugio y la libertad que jamás tuvo.
* **La Ciudad (18-20 años):** Se muda a la ciudad a esa edad buscando mejores oportunidades (antes de la muerte de su madre). Allí se siente abrumado, juzgado y vigilado por el entorno urbano.
* **La Casa Anhelada:** Un recuerdo idealizado de una casa colorida de cuento estadounidense representa el hogar, la calidez y el amor que nunca experimentó, aunque marcada por las grietas sonoras de su entorno original.

---

## 2. Cambios en la Interfaz y Feedback de Juego

| Elemento Actual | Nuevo Planteamiento | Significado Narrativo |
| --- | --- | --- |
| Contador de *"Muertes"* | **"Número de intentos"** | Enfatiza la perseverancia y la resistencia en lugar del fracaso definitivo. |
| Mensaje al caer / perder | **"Aún no quieres irte"** | La voz de la conciencia recordando a Adán su deseo subconsciente de aferrarse a la vida. |

---

## 3. Canales Narrativos y Progresión Audio-Visual

1. **Evolución Sonora:** Transición desde el ruido blanco inicial hacia una música etérea, la introducción de susurros, reflejos sonoros de peleas de fondo, murmullos con diálogos en la comunidad, distorsión en el clímax y el silencio/armonía final.
2. **Mensajes de Fragmento (`FragmentData.message`):** Frases breves al recoger cada fragmento que revelan aspectos emocionales del pasado de Adán.
3. **Pistas de Nivel (`LevelHint`):** Mensajes ambientales al iniciar cada nivel.
4. **Tarjeta de inicio de nivel:** al empezar cada nivel, a pantalla completa, "Nivel N", su nombre y lo que representa en la historia de Adán ("Pulsa Espacio para continuar"). Al cruzar el portal, un destello blanco lleva al siguiente nivel, que sale de ese blanco con su tarjeta. *(Antes era una pantalla con texto reflexivo al final; los textos "Fin de Nivel" de abajo quedan como referencia de diseño.)*

---

## 4. Estructura y Narrativa Nivel por Nivel (9 Niveles)

### **Nivel 1 · El Despertar del Silencio**

* **Concepto / Entorno:** Espacio abstracto y geométrico de tuteo y aprendizaje.
* **Sonido / Ambiente:** Ruido blanco sutil. Sin música. Pizca de tutorial para mecánicas básicas.
* **Estado de Adán:** Forma luminosa incipiente, reconectando con los sentidos primarios.
* **Recuerdo:** El primer destello de consciencia tras el impacto.
* **Pista inicial:** *"Respira... Escucha el vacío. El viaje para recordar comienza aquí."*
* **Fin de Nivel:** *"El primer destello se ha encendido. Pero la mente aún está envuelta en estática."*

### **Nivel 2 · El Primer Eco**

* **Concepto / Entorno:** Entorno cavernoso y sereno. Comienzo del reconocimiento.
* **Sonido / Ambiente:** Entra una música muy tenue, etérea y flotante.
* **Estado de Adán:** Empieza a asimilar dónde está y qué está ocurriendo.
* **Recuerdo:** La sensación de estar atrapado en la penumbra buscando una salida.
* **Pista inicial:** *"La melodía del pensamiento vuelve a fluir pacientemente."*
* **Fin de Nivel:** *"La estática cede lugar a la música. Estás comenzando a entender."*

### **Nivel 3 · Susurros en el Aire (Anhelo Nocturno)**

* **Concepto / Entorno:** Espacio alto y etéreo que representa la idea de las estrellas y la luna, pero **sin mostrarlas explícitamente aún**. El entorno permanece como flotando en el aire/penumbra.
* **Sonido / Ambiente:** Música tenue acompañada de los **primeros susurros** distantes que parecen flotar en el espacio.
* **Estado de Adán:** El personaje aparece **acurrucado** en ciertos puntos, reflejando su vulnerabilidad y el refugio que anhela pero que aún no puede ver del todo.
* **Pista inicial:** *"Sientes el aire de las estrellas... aunque aún no puedas ver la luna, sus voces ya se escuchan."*
* **Fin de Nivel:** *"Te acurrucas buscando la luz del cielo. Los susurros empiezan a tomar forma."*

### **Nivel 4 · Las Raíces de la Granja** *(Fusión de niveles 4 y 5 anteriores)*

* **Concepto / Entorno:** Bosque con estética de granja rural. El agua fluye por la parte inferior (río/cascada de su infancia).
* **Sonido / Ambiente:** Rumor de agua corriente mezclado con armonías acústicas lejanas.
* **Revelación Clave:** Se revela su nombre (**Adán**). Aparecen referencias a su origen humilde, su madre y sus 4 hermanos.
* **Estado de Adán:** Se enfatizan sus primeros miedos y la carga del trabajo prematuro sin niñez.
* **Pista inicial:** *"Adán... El agua recuerda el río donde solías mirar las estrellas."*
* **Fin de Nivel:** *"Recordaste tu nombre, Adán. Recordaste a tu madre, a tus hermanos y el peso de crecer antes de tiempo."*

### **Nivel 5 · La Sombra del Padre**

* **Concepto / Entorno:** Entorno amenazante y sombrío.
* **Enemigos / Simbología:** Los lobos representan el miedo encarnado, el abuso y la tensión constante en el hogar paterno.
* **Revelación Clave:** Al final del nivel se revela la partida y abandono definitivo del padre.
* **Pista inicial:** *"Hay sombras que persiguen porque nunca aprendimos a encararlas."*
* **Fin de Nivel:** *"Los lobos se alejan. El padre se fue, dejando un silencio pesado pero también el fin del miedo."*

### **Nivel 6 · La Mirada del Asfalto** *(Anteriormente Nivel 8)*

* **Concepto / Entorno:** Ciudad de grandes edificios verticales. Adán llega aquí entre los 18 y 20 años buscando oportunidades (antes de la muerte de su madre).
* **Jugabilidad / Riesgo:** Los edificios proyectan **focos / reflectores de luz** que se mueven rastreando el área. Si un foco atrapa a Adán, es **juzgado/destruido (muere)**, obligando a intentar de nuevo.
* **Simbología / Emoción:** La sensación abrumadora de sentirse observado, evaluado y condenado por la sociedad urbana.
* **Sonido / Ambiente:** Ruido urbano distanciado, zumbido mecánico de proyectores y metrónomo tenso.
* **Pista inicial:** *"Buscabas un futuro, pero la ciudad solo aprendió a juzgarte. Evita las luces."*
* **Fin de Nivel:** *"Te sentías observado y diminuto entre el concreto. Querías huir de las miradas."*

### **Nivel 7 · Murmullos en el Pueblo**

* **Concepto / Entorno:** Pueblo pequeño bajo la lluvia/niebla. Arquitectura de iglesia y plaza.
* **Sonido / Ambiente:** Murmullos de voces con diálogos fragmentados de los habitantes.
* **Revelación Clave:** Adán regresa/enfrenta la muerte de su madre. En la iglesia se reúnen los murmullos alrededor de este suceso.
* **Recorrido de la iglesia:** el fragmento del molino abre la puerta de la iglesia. Dentro, el ataúd de la madre entre velas y lirios: el fragmento que flota sobre él es la despedida. Al recogerlo, unos escalones suben por fuera hasta el tejado y aparece allí el último fragmento (antes no se ve), junto al núcleo y la campana.
* **Pista inicial:** *"Las voces del pueblo traen el eco de un dolor antiguo."*
* **Fin de Nivel:** *"En la iglesia te despediste de ella. El portal se abre con la luz de tu duelo."*

### **Nivel 8 · La Casa Anhelada y el Patio** *(Fusión de niveles 9 y 10 anteriores)*

* **Concepto / Entorno:**
  * **Interior:** Una casa super colorida e idealizada (estilo cuento estadounidense de época), donde Adán se siente amado como un niño en la infancia que nunca tuvo.
  * **Exterior:** Conecta al final hacia el patio soleado habitado por abejitas y vegetación.
* **Sonido / Ambiente:** Música cálida y melódica de infancia de cuento, pero **con ruidos lejanos de peleas / discusiones de fondo**, representando la realidad violenta que siempre intentó acallar con su imaginación.
* **Pista inicial:** *"Esta es la casa de cuento que soñabas... aunque de fondo aún resuenen los viejos gritos."*
* **Fin de Nivel:** *"Viviste la calidez del hogar anhelado, entendiendo que el amor que deseabas siempre estuvo en ti."*

### **Nivel 9 · El Salto de Fe**

* **Concepto / Entorno:** Ascenso vertical por la fachada exterior del edificio desde el que Adán cayó. Escalada ascendente dramática.
* **Sonido / Ambiente:** Música distorsionada, acelerada y caótica, que refleja la crisis del momento del salto.
* **Clímax de Jugabilidad:** Al llegar a la cima del edificio, Adán debe **saltar al vacío** para recoger el último fragmento de recuerdo mientras flota/cae en el aire.
* **La caída: la vida al revés.** Al atrapar el fragmento, Adán cae durante alrededor de un minuto y revive su vida desde el final hasta el origen:
  1. **La ciudad deja de mirar** (nivel 6): los reflectores que lo juzgaban se apagan uno a uno.
  2. **La madre** (nivel 7, corte): en una habitación a la luz de una vela, su silueta (con la etiqueta *"Mamá"*) abre los brazos: *"Mi niño…"*. El jugador pulsa para **abrazarla** (la escena espera hasta que lo haga): Adán entra, se abrazan y, después, ella se deshace en luz cálida: *"No tienes que cargar con todo tú solo."*
  3. **El padre se va** (nivel 5): su sombra (con la etiqueta *"Padre"*) se aleja por el camino; los lobos se sientan y se convierten en luciérnagas.
  4. **Los hermanos** (nivel 4, corte): de día, junto al río y la casa del campo, Adán niño carga leña. Sus cuatro hermanos llegan corriendo y lo rodean: *"¡Adán! ¡Ven a jugar al río!"*, *"Deja la leña… hoy no."*. El jugador pulsa para **soltar la leña**: la lanza por el aire y todos juegan.
  5. **Las estrellas** (nivel 3, corte): de noche junto al río, el cielo se llena de estrellas y sale la luna, lo que el nivel 3 solo insinuaba: *"Ahí estaban. Siempre estuvieron ahí."*
  6. **La voz**: la madre y los hermanos susurran *"Aún no quieres irte…"*, la misma frase que acompaña cada intento durante el juego.
* **Final Abierto:**
  * Al terminar la caída, la pantalla se envuelve en luz blanca.
  * Queda abierto si despierta físicamente en el hospital o si muere en paz; lo vital es el viaje de aceptación, reconciliación y el renacer del **deseo de vivir y resistir**.
* **Pista inicial:** *"Sube una última vez. Mira hacia abajo y elige volver a sentir."*
* **Cierre / Pantalla Final:**
  > *"No importa lo alto que caigas... siempre hay una voz que te pide intentar una vez más. Adán volvió a abrir los ojos al significado de existir."*
* **Frase final del juego:** tras los créditos, con el número de intentos de esa partida: *"Lo intentaste N veces. Y sigues aquí."*

---

## 5. Tabla Resumen de Progresión

| Niv. | Entorno / Escena | Recuerdo / Emoción | Sonido / Música | Hito Narrativo y Mecánico |
| --- | --- | --- | --- | --- |
| **1** | Santuario abstracto | Conciencia inicial | Ruido blanco | Tutorial + Interfaz "Intentos" |
| **2** | Cavernas serenas | Asimilación | Música tenue / etérea | Primer destello de comprensión |
| **3** | Espacio etéreo (alto) | Anhelo de estrellas / Luna | Susurros en el aire | Estrellas implícitas, Adán acurrucado |
| **4** | Granja y río | Infancia / Campo / Familia | Rumor de agua | Revelación del nombre **Adán** |
| **5** | Bosque sombrío | Miedo al padre / Abuso | Lobos / Música tensa | Abandono del padre |
| **6** | Edificios de la ciudad | Mudanza 18-20 años / Paranoia | Focos de luz + metrónomo urbano | Focos que matan al detectar |
| **7** | Pueblo e Iglesia | Muerte de la madre | Murmullos con diálogos | Fragmento en la iglesia y portal |
| **8** | Casa colorida y patio | Infancia idealizada de cuento | Música cálida + **peleas de fondo** | Casa de cuento + abejitas en patio |
| **9** | Ascenso al edificio | Intento de suicidio / Salto | Distorsionada $\rightarrow$ Luz | Caída libre, fragmento final y cierre abierto |
