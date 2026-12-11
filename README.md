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

Aqui se puede observa el como inicia el formulario



<img width="490" height="272" alt="image" src="https://github.com/user-attachments/assets/39838a1c-cd40-413d-8c68-4f909aec1d39" />

Aqui podemos observa un producto antes de ser registrado en el formulario



<img width="487" height="272" alt="image" src="https://github.com/user-attachments/assets/9c56f96d-8a1d-460f-8097-684932c097da" />

El mensaje que se presenta al momento de registrar el producto



<img width="490" height="60" alt="image" src="https://github.com/user-attachments/assets/5d7c41a4-c205-41aa-a226-4db266e1bf7e" />

El apartado de Existencia actual mas el total de el inventario



<img width="485" height="269" alt="image" src="https://github.com/user-attachments/assets/150ed907-cd5f-4fe4-b8f3-013798705867" />

Como se muestra antes de retirar un producto marcando la cantidad (Casilla de movimiento) y aclarando que quiere ser salida



<img width="485" height="272" alt="image" src="https://github.com/user-attachments/assets/f4babf6b-b1fb-404d-a5a0-529a1ad5a2b9" />

La confirmacion de la accion



<img width="485" height="274" alt="image" src="https://github.com/user-attachments/assets/7e8e54ad-ba97-44a4-8402-34f543b8b145" />

Y el como se muestra despues de completarla



<img width="476" height="32" alt="image" src="https://github.com/user-attachments/assets/175c4d45-aa59-4bce-820d-485b65bdb977" />

Aqui el como se muestra despues de haber usando la opcion de movimiento de entrada



<img width="485" height="275" alt="image" src="https://github.com/user-attachments/assets/642a8e7f-3f42-49aa-98d9-970fb554abd6" />

Error comun #1 El intentar retirar queriendo una cantidad superior de lo que hay en inventario



<img width="481" height="273" alt="image" src="https://github.com/user-attachments/assets/14596277-a67f-4806-a2ce-4c7ccd3f3a1b" />

Error comun #2 Cuando se quiere registrar un productos sin completar los campos necesario (Codigo, Producto, Costo, Existencia y Minimo)



<img width="485" height="272" alt="image" src="https://github.com/user-attachments/assets/ef9736f3-dc44-4727-b6de-55c745a1ea9d" />

Error comun #3 Cuando se insertar valores no compatibles con los campos



<img width="475" height="269" alt="image" src="https://github.com/user-attachments/assets/942edf28-e49c-4a2f-96be-c942ed33a1ce" />
Error comun #4 Cuando se quiere usar el aplicar pero sin registrar un nuevo producto


