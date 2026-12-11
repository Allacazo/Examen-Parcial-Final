Nombre Completo: Matheus Jesus Jose

Matricula: 2023-0918

Descripcion del programa: El programa presentado llamado Control de invertario La economia (Examen Parcial Final) nos permite registrar productos y administrar diferentes estados de este,
Como son, Su costo, El total de existencia, El minimo, Y cuando ya esta registrado administra su movimiento de entrada como de salida. Tambien aparecera un espacio llamado existencia acual donde se presenta todas aquellas modificaciones, Principalmente la existencia actual y el valor total de ese inventario (Que no deja de ser una suma de aquellos productos de la misma clase)

Está hecho en C# con Windows Forms. El formulario principal se llama Form1. El archivo Form1.Designer.cs contiene los controles de la ventana y Form1.cs contiene las instrucciones para validar los datos, registrar el producto y aplicar los movimientos. Program.cs inicia el formulario. Para señalar errores se usa ErrorProvider, y para mostrar mensajes y pedir confirmaciones se usa MessageBox.
Datos de entrada

El usuario ingresa o selecciona:
- Código del producto, de tres dígitos.
- Nombre del producto.
- Costo, como número decimal mayor que cero.
- Existencia inicial, como número entero desde cero.
- Cantidad mínima, como número entero mayor que cero.
- Cantidad del movimiento, como número entero mayor que cero.
- Tipo de movimiento: entrada o salida.
Proceso
Al registrar el producto, el programa valida los campos, guarda los datos en variables y bloquea los campos del producto. Luego calcula el valor inicial del inventario.

Al aplicar una entrada, suma las unidades a la existencia. Para una salida, pide confirmación y comprueba que la cantidad no supere las unidades disponibles. Después del movimiento, actualiza la existencia y calcula nuevamente el valor del inventario.
- Valor del inventario = existencia × costo.
- Existencia nueva en una entrada = existencia actual + unidades ingresadas.
- Existencia nueva en una salida = existencia actual − unidades retiradas.
Si la existencia queda igual o por debajo de la cantidad mínima, el programa muestra una advertencia para reponer el producto.
Datos de salida
El programa muestra:
- La existencia actual del producto.
- El valor actualizado del inventario.
- Un mensaje cuando el producto se registra correctamente.
- Un error si los datos no son válidos o si la salida supera la existencia.
- Una confirmación antes de aplicar una salida y antes de cerrar el programa.
- Una advertencia cuando el producto requiere reposición.

- Ejemplos del programa en pleno funcionamiento y errores comunes.

- <img width="488" height="275" alt="image" src="https://github.com/user-attachments/assets/986f315e-954f-4a93-908f-6a65cad74de1" />
Aqui se puede observa el como inicia el program
