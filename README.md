# Caso 2 – Reservas de Hotel ("Brisas del Este")

## Nombre y matrícula
* **Nombre:** Kelvin Isaac Adames Mota 
* **Matrícula:** 2026-0029

## Descripción
Aplicación de escritorio en C# Windows Forms (`frmReservas`) para el hotel **Brisas del Este** (habitaciones numeradas del **101 al 120**). Permite registrar reservas, validar datos de entrada mediante `ErrorProvider`, calcular importe con descuento por estadía desde 5 noches, aplicar el 18% de ITBIS, obtener el total a pagar, llevar un contador de reservas y un acumulador de ingresos, limpiar para nuevas reservas y salir con confirmación.

## Datos de entrada
* **Huésped (`txtHuesped`):** nombre del huésped (no vacío; sin números ni símbolos).
* **Teléfono (`txtTelefono`):** número telefónico de 10 dígitos (se permiten guiones).
* **Habitación (`txtHabitacion`):** número entero entre `101` y `120`.
* **Tipo de habitación (`cboTipo`):** `Sencilla` (RD$ 2,000/noche), `Doble` (RD$ 3,200/noche) o `Suite` (RD$ 5,500/noche).
* **Noches (`txtNoches`):** cantidad entera de noches entre `1` y `30`.

## Proceso
1. **Validación (`ErrorProvider`):** verifica cada campo al intentar registrar. Si hay errores, marca el control correspondiente y muestra un mensaje de **Error**.
2. **Alerta por estadía prolongada (`Warning`):** si la cantidad de noches es mayor a `15`, muestra una advertencia indicando que requiere confirmación de gerencia.
3. **Confirmación (`Question`):** solicita confirmar la reserva mediante un cuadro **Sí/No**.
4. **Cálculo:**
   * `Subtotal = Tarifa por noche × Noches`
   * Si `Noches >= 5`, se aplica **10% de descuento** (`Importe = Subtotal × 0.90`); en caso contrario, `Importe = Subtotal`.
   * `ITBIS = Importe × 0.18`
   * `Total = Importe + ITBIS`
5. **Registro y acumulados:** incrementa el contador de reservas en `1`, suma el `Total` al acumulador de ingresos, muestra los resultados en `lblImporte` y `lblReserva`, y desactiva los campos de entrada y el botón **Registrar**.
6. **Nueva reserva y salida:** **Nueva reserva** limpia los campos y habilita nuevamente el registro sin borrar los acumulados; **Salir** pide confirmación antes de cerrar.

## Salida
* **Detalle de la reserva (`lblImporte`):** muestra `Importe`, `ITBIS` y `Total` en `RD$`.
* **Acumulados (`lblReserva`):** muestra la cantidad de reservas registradas y el total acumulado de ingresos en `RD$`.
* **Mensajes (`MessageBox`):**
  * **Error:** campos inválidos.
  * **Warning:** estadía de más de 15 noches (requiere confirmación de gerencia).
  * **Question (Sí/No):** confirmar reserva y confirmar salida.
  * **Information:** reserva registrada con número de habitación y total.

## Caso de prueba
* **Reserva 1:** Habitación `101`, tipo `Sencilla`, `2` noches → Importe: `RD$ 4,000.00`, ITBIS: `RD$ 720.00`, Total: `RD$ 4,720.00`.
* **Reserva 2:** Habitación `105`, tipo `Doble`, `5` noches → Importe: `RD$ 14,400.00`, ITBIS: `RD$ 2,592.00`, Total: `RD$ 16,992.00`.
* **Resultado acumulado:** `2` reservas, ingresos `RD$ 21,712.00`.

## Capturas de pantalla
* **Formulario inicial:** <img width="502" height="181" alt="Captura de pantalla 2026-12-17 175735" src="https://github.com/user-attachments/assets/d64c7721-07c2-455d-95f7-2fe65903fedd" />

* **Error de validación (`ErrorProvider` + `Error`):** <img width="505" height="211" alt="Captura de pantalla 2026-12-17 180041" src="https://github.com/user-attachments/assets/bba07f2f-f67d-425b-b37e-07ec31e385ee" />

* **Alerta de gerencia (`Warning` > 15 noches):** <img width="503" height="226" alt="Captura de pantalla 2026-12-17 180231" src="https://github.com/user-attachments/assets/e5f09be4-091d-4d7d-8803-c22ca17ac1d8" />

* **Confirmación (`Question` Sí/No):** <img width="503" height="224" alt="Captura de pantalla 2026-12-17 180245" src="https://github.com/user-attachments/assets/59347be7-c306-4920-86ff-caf7a8a2052c" />

* **Reserva registrada (`Information`):** <img width="504" height="227" alt="Captura de pantalla 2026-12-17 180315" src="https://github.com/user-attachments/assets/f74ef50f-0a8e-4490-bec8-70a3b9384c7d" />

* **Prueba habitación 101:** <img width="504" height="179" alt="Captura de pantalla 2026-12-17 191010" src="https://github.com/user-attachments/assets/bc614d40-b128-47f7-a27c-1954a8138df5" />

* **Prueba habitación 105 y acumulado final:** <img width="501" height="180" alt="Captura de pantalla 2026-12-17 191200" src="https://github.com/user-attachments/assets/949f8a48-2fa3-43be-ad0b-652e14abc667" />
<img width="503" height="181" alt="Captura de pantalla 2026-12-17 191217" src="https://github.com/user-attachments/assets/73d440cf-87f2-4a93-ab24-cea6f9e73773" />
