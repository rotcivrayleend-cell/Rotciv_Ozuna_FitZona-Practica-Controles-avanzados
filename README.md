# Gimnasio FitZona – Inscripción
## Actividad: Paneles y agrupamiento de controles (Windows Forms, C#)

## 1. Datos del estudiante
- **Nombre:**  Rotciv Ozuna
- **Matrícula:** 2025-2501

## 2. Descripción del programa
Aplicación de escritorio en Windows Forms (C#) para el gimnasio FitZona. Captura los datos del cliente, su plan, los servicios adicionales y la forma de pago, y calcula el total mensual a pagar. Los controles están organizados con Panel y GroupBox.

## 3. Datos de entrada
- Nombre completo y teléfono del cliente.
- Edad (de 14 a 80, con NumericUpDown).
- Plan (uno): Básico RD$ 1,200 · Estándar RD$ 1,800 · Premium RD$ 2,500.
- Servicios adicionales: Entrenador personal RD$ 1,000 · Casillero RD$ 300 · Clases de spinning RD$ 500.
- Forma de pago: Efectivo (5 % de descuento) · Tarjeta (3 % de recargo) · Transferencia (sin cambio).

## 4. Proceso
1. **Subtotal** = plan + servicios adicionales.
2. **Descuento** = 5 % del subtotal si paga en efectivo.
3. **Recargo** = 3 % del subtotal si paga con tarjeta.
4. **Total** = subtotal − descuento + recargo.

**Validaciones:** nombre y teléfono no vacíos, plan seleccionado y forma de pago seleccionada.
Los servicios adicionales permanecen deshabilitados hasta elegir un plan, y el resumen permanece oculto hasta realizar un cálculo válido.

## 5. Salida
Se muestran el subtotal, el descuento, el recargo y el total a pagar, todos con dos decimales.

**Ejemplo:** plan Estándar, casillero y spinning, pagado en efectivo: subtotal RD$ 2,600.00 · descuento RD$ 130.00 · recargo RD$ 0.00 · **total RD$ 2,470.00**.

## 6. Capturas de pantalla

**Estado inicial**

![Estado inicial](Capturas/CAP1_INICIO.png)

**Con un cálculo realizado**

![Cálculo realizado](Capturas/CAP2_CALCULO.png)

**Con un mensaje de validación**

![Mensaje de validación](Capturas/CAP3_ERRORNOM.png)
