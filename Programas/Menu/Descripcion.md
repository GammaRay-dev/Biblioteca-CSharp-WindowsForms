# Programa: Menú de Windows Forms

## 1. Descripción general

Aplicación desarrollada en C# Windows Forms
que utiliza un formulario principal como
contenedor de formularios secundarios.

El programa permite acceder a dos formularios:

- Inventario
- Contabilidad

El objetivo principal es demostrar el manejo
de formularios MDI mediante opciones de menú.

## 2. Archivos principales

### Form1.cs

Contiene la lógica del formulario principal.

Sus funciones incluyen:

- Abrir formularios secundarios.
- Establecer el formulario principal como
  contenedor MDI.
- Cerrar formularios secundarios abiertos.
- Maximizar el formulario Inventario.
- Cerrar la aplicación.

### Inventario.cs

Formulario secundario que contiene un evento
Click asociado a un botón.

Al ejecutarse, modifica la propiedad Text
del control txt_mensaje con el valor
"Inventario".

### Contabilidad.cs

Formulario secundario que contiene un evento
Click asociado a un botón.

Al ejecutarse, modifica la propiedad Text
del control txt_mensaje con el valor "Hola".

## 3. Estructuras de programación

El proyecto contiene ejemplos de:

- Clases y constructores.
- Herencia de Form.
- Métodos privados.
- Manejo de eventos Click.
- Creación de objetos.
- Utilización de foreach.
- Acceso a propiedades de objetos.
- Manejo de formularios MDI.
- Reutilización de métodos.

## 4. Métodos importantes

### cerrarVentanas()

Recorre los formularios secundarios abiertos
mediante foreach y ejecuta Close() sobre ellos.

Se utiliza antes de abrir otro formulario
desde el menú principal.

### contabilidadToolStripMenuItem_Click()

Cierra los formularios secundarios abiertos,
crea una instancia de Contabilidad y la
muestra dentro del formulario principal.

### inventarioToolStripMenuItem_Click()

Cierra los formularios secundarios abiertos,
crea una instancia de Inventario, establece
su contenedor MDI y la muestra maximizada.

## 5. Aplicaciones como referencia

Este proyecto puede utilizarse como referencia
para desarrollar aplicaciones que necesiten:

- Un menú principal.
- Múltiples formularios.
- Navegación entre formularios MDI.
- Manejo de eventos de botones.
- Modificación de propiedades de controles.
- Métodos para realizar operaciones comunes.

## 6. Observaciones

El código original debe conservarse sin
modificaciones.

Las nuevas aplicaciones deberán utilizar
las estructuras documentadas como referencia
principal, adaptándolas cuando sea necesario.

Esta descripción se basa en el análisis de
Form1.cs, Inventario.cs y Contabilidad.cs.
