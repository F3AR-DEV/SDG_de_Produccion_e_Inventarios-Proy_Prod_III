# Sistema de Gestión de Producción e Inventarios - (Proy Prod III)

## Descripción

**Stock MGM** es un **Sistema de Gestión de Producción e Inventarios** diseñado para ayudar a las empresas a planificar y controlar sus procesos productivos de manera eficiente.

### ¿Qué hace este software?

Permite gestionar el ciclo completo de inventarios y producción a través de herramientas avanzadas como:

- **Modelo Q (EOQ)**: Calcula la cantidad óptima de pedido.
- **MRP (Planeación de Requerimientos)**: Planifica materiales para cumplir con la producción.
- **Planeación Agregada**: Equilibra la oferta y demanda a mediano plazo.
- **Análisis ABC**: Clasifica inventarios según su importancia.

Este sistema de escritorio, desarrollado en **C# (WPF)**, ofrece una interfaz moderna y usa una base de datos local para facilitar su implementación sin servidores complejos.

## Tecnologías Utilizadas

- **Lenguaje**: C# (.NET Framework 4.7.2)
- **Framework UI**: WPF (Windows Presentation Foundation)
- **Base de Datos**: [SQLite](https://www.sqlite.org/) (Base de datos relacional ligera, embebida y sin servidor)
- **Diseño**: [MaterialDesignInXamlToolkit](http://materialdesigninxaml.net/) (Material Design para WPF)
- **Gráficos**: [OxyPlot](https://oxyplot.github.io/) (Gráficos cartesianos y visualización de datos)
- **Manejo de Excel**: SpreadsheetLight (Manipulación de archivos .xlsx)
- **Iconografía**: FontAwesome

## Requisitos Previos

Para ejecutar y compilar este proyecto necesitas:

- **Visual Studio 2019 o 2022** (Community, Professional o Enterprise)
- Cargas de trabajo de **Desarrollo de escritorio de .NET** instaladas en Visual Studio.
- **.NET Framework 4.7.2 Developer Pack** (generalmente incluido con VS).

## Instrucciones de Instalación y Ejecución

### 1. Clonar el Repositorio

Clona este repositorio en tu máquina local usando Git:

```bash
git clone https://github.com/F3AR-DEV/SDG_de_Produccion_e_Inventarios-Proy_Prod_III.git
```

O descarga el código fuente como un archivo ZIP y extráelo.

### 2. Abrir el Proyecto

1.  Navega a la carpeta del proyecto.
2.  Haz doble clic en el archivo de solución `Software de Producción.sln` para abrirlo en Visual Studio.

### 3. Restaurar Paquetes NuGet

Es crucial restaurar las dependencias antes de compilar.

1.  En el **Explorador de Soluciones** de Visual Studio, haz clic derecho sobre la **Solución 'Software de Producción'**.
2.  Selecciona **Restaurar paquetes NuGet**.
    - Esto descargará automáticamente las librerías necesarias como LiteDB, OxyPlot, MaterialDesign, etc., listadas en `packages.config`.

### 4. Compilar la Solución

1.  Ve al menú **Compilar** -> **Recompilar Solución**.
2.  Verifica que no haya errores en la ventana de "Lista de errores".

### 5. Ejecutar la Aplicación

1.  Presiona `F5` o haz clic en el botón de **Iniciar** (triángulo verde) en la barra de herramientas.
2.  La aplicación debería iniciarse, mostrando la ventana de Login o la pantalla principal.

## Notas Adicionales

- **Base de Datos**: El sistema utiliza **SQLite**. Se creará automáticamente un archivo de base de datos local (comúnmente con extensión `.db` o `.sqlite`) en la carpeta de ejecución (`bin\Debug` o `bin\Release`) si no existe. No necesitas instalar ningún servidor SQL.
- **Usuarios por Defecto**: Si es la primera vez que inicia, revisa si el sistema permite registrar un usuario o si hay credenciales predeterminadas en el código (clase `Login.xaml.cs` o `App.xaml.cs`).

## Estructura del Proyecto

- **Modelo/**: Clases que representan los datos y la lógica de negocio (Producto, PlanAgregado, etc.).
- **Vista/**: Ventanas y pantallas de la interfaz de usuario (Login, MainWindow).
- **Vista.UserControls/**: Controles de usuario reutilizables para diferentes módulos (MRP, Inventario).
- **Utils/**: Clases de utilidad y helpers.

## Módulos del Sistema

El sistema cuenta con los siguientes módulos accesibles desde el menú lateral:

1.  **Productos**: Gestión de inventario (CRUD). Permite registrar, editar y eliminar productos, así como visualizar precios y stock.
2.  **Modelo Q (EOQ)**: Cálculo del Lote Económico de Pedido. Ayuda a determinar la cantidad óptima de pedido que minimiza los costos totales de inventario y gestión de pedidos.
3.  **MRP (Planeación de Requerimientos de Materiales)**: Sistema para planificar la producción y el control de inventarios. Garantiza que los materiales estén disponibles para la producción y los productos estén disponibles para la entrega a los clientes.
4.  **Planeación Agregada**: Herramienta para la planificación a mediano plazo (3 a 18 meses). Permite equilibrar la oferta y la demanda mediante estrategias como:
    - **Persecución**: Ajustar la producción a la demanda (contrataciones/despidos).
    - **Fuerza Nivelada**: Mantener una fuerza laboral constante.

## Credenciales de Acceso

Actualmente, el módulo de **Login** está configurado en modo de demostración.

- **Usuario**: Cualquiera (no validado)
- **Contraseña**: Cualquiera (no validada)
- Simplemente haz clic en el botón **"Login"** para acceder al sistema principal.

---

# 📘 Manual de Usuario

## Sistema de Gestión de Inventario – Módulos de Producción

Universidad Nacional de Ingeniería  
Facultad de Ciencias y Sistemas  
Carrera de Ingeniería de Sistemas

---

## 1. Descripción general del sistema

El sistema de Gestión de Inventario es una aplicación de escritorio desarrollada en **C# con WPF (.NET Framework)**.  
Permite apoyar la toma de decisiones en la gestión de inventarios y planificación de la producción mediante modelos matemáticos clásicos.

El sistema está compuesto por los siguientes módulos:

- Módulo de Gestión de Inventarios (Modelo Q)
- Módulo de Planificación de Requerimientos de Materiales (MRP)
- Módulo de Planeación Agregada

La navegación entre módulos se realiza mediante un **menú lateral**.

---

## 2. Módulo de Gestión de Inventarios

### 2.1 Modelo Q (EOQ)

El objetivo de este módulo es calcular los parámetros del **Modelo Q (Cantidad Económica de Pedido – EOQ)** utilizando **demanda mensual**, con el fin de optimizar los costos de inventario y pedidos.

### Supuestos del Modelo Q

El sistema trabaja bajo los siguientes supuestos:

- La demanda es **determinística y constante**
- El tiempo de entrega es constante
- No hay faltantes
- El reabastecimiento es instantáneo
- El horizonte de análisis es **mensual**
- **Tipo de demanda**: Mensual (Si se requiere anual, el sistema la convierte: Demanda anual = Demanda mensual × 12).

### Pasos de uso:

1. Seleccionar el módulo **MODELO Q** en el menú lateral.
2. Elegir el **tipo de demanda** (Mensual).
3. Ingresar los siguientes datos:

| Campo            | Descripción                                |
| ---------------- | ------------------------------------------ |
| Producto         | Nombre del producto                        |
| Tipo de demanda  | Mensual                                    |
| Demanda          | Unidades demandadas por mes                |
| Costo de pedir   | Costo fijo por realizar un pedido          |
| Costo de almacén | Costo de mantener una unidad en inventario |
| Plazo de entrega | Días que tarda el proveedor                |

4. Presionar el botón **Calcular** para obtener los resultados.
5. El botón **Limpiar** borra todos los campos del formulario.

### Resultados obtenidos:

- Cantidad óptima de pedido (Q)
- Punto de reorden (ROP)
- Número de pedidos
- Tiempo entre pedidos
- Costo total
- Gráfica de comportamiento del inventario

### Ejemplo de datos (Seed del sistema)

#### Producto: **Coca Cola 1L**

| Datos                    | Valor        |
| ------------------------ | ------------ |
| Producto                 | Coca Cola 1L |
| Tipo de demanda          | Mensual      |
| Demanda                  | 50           |
| Costo de pedir           | 500          |
| Costo de almacén         | 10           |
| Plazo de entrega en días | 10           |

### Fórmula del Modelo Q (EOQ)

La cantidad económica de pedido se calcula con la siguiente fórmula:

$$ Q^\* = \sqrt{\frac{2DS}{H}} $$

Donde:

- **D** = Demanda Anual
- **S** = Costo de Pedir (Setup Cost)
- **H** = Costo de Almacenar (Holding Cost)

---

## 3. Módulo de Planificación de Requerimientos de Materiales (MRP)

Este módulo permite planificar los requerimientos de producción para productos con **demanda independiente**.

### 3.1 Ingreso del Plan Maestro de Producción

Existen **dos formas** de ingresar la demanda:

#### Opción 1: Ingreso manual

1. Seleccionar el módulo **MRP** en el menú lateral.
2. Ingresar la demanda en el campo **Demanda**.
3. Presionar el botón **Insertar demanda**.
4. Repetir el proceso para cada período (semana).

Ejemplo:

| Semana | Demanda |
| ------ | ------- |
| 1      | 50      |
| 2      | 60      |
| 3      | 70      |
| 4      | 60      |

---

#### Opción 2: Ingreso mediante Excel

1. Presionar el botón con el ícono de **Excel**.
2. Seleccionar un archivo con el siguiente formato:

| Semana | Demanda |
| ------ | ------- |
| 1      | 50      |
| 2      | 60      |
| 3      | 70      |
| 4      | 60      |

⚠️ Es obligatorio respetar el formato para evitar errores.

---

### 3.2 Ingreso de datos adicionales

Después de ingresar la demanda, se deben completar los siguientes campos:

| Dato                  | Ejemplo |
| --------------------- | ------- |
| Costo por unidad      | 10      |
| Costo de pedir        | 47      |
| Tasa de mantenimiento | 0.5%    |

Luego:

1. Seleccionar el modelo de cálculo:
   - Lote a Lote
   - Lote Óptimo
2. Presionar **Calcular**.

### Resultados:

- Producción por período
- Inventario
- Costo de pedir
- Costo de mantenimiento
- Costo total

---

## 4. Módulo de Planeación Agregada

Este módulo permite evaluar estrategias de producción a mediano plazo.

### 4.1 Ingreso del Plan Maestro

Se puede ingresar la información de dos maneras:

#### Opción 1: Manual

1. Ingresar la **demanda**.
2. Ingresar los **días laborales**.
3. Presionar **Insertar demanda**.
4. Repetir hasta completar el plan.

Ejemplo:

| Semana | Demanda | Días laborales |
| ------ | ------- | -------------- |
| 1      | 1000    | 22             |
| 2      | 1500    | 19             |
| 3      | 1100    | 21             |

---

#### Opción 2: Excel

Seleccionar un archivo Excel con el siguiente formato:

| Semana | Demanda | Días laborales |
| ------ | ------- | -------------- |
| 1      | 1800    | 22             |
| 2      | 1500    | 19             |
| 3      | 1100    | 21             |

---

### 4.2 Ingreso de datos del plan agregado

Completar el formulario con los siguientes valores:

| Dato                        | Ejemplo |
| --------------------------- | ------- |
| Costo materia prima         | 100     |
| Costo mantenimiento         | 1.5     |
| Costo contratación          | 200     |
| Costo despido               | 250     |
| Costo tiempo normal         | 4       |
| Tiempo requerido por unidad | 5       |
| Inventario inicial          | 400     |
| Stock de seguridad (%)      | 25      |
| Fuerza laboral inicial      | 53      |

Presionar **Calcular estrategia**.

---

### Resultados obtenidos:

- Costos de contratación
- Costos de despido
- Costos de mantenimiento
- Costos de producción
- Costo total del plan agregado
- Estrategia aplicada (Persecución)

---

## 5. Recomendaciones

1. Utilizar **Windows 10 o superior**.
2. Respetar los formatos de Excel indicados.
3. No dejar campos obligatorios vacíos.
4. Limpiar el formulario antes de ingresar nuevos datos.

---

📌 Documento basado en el **Manual de Usuario – Sistema de Gestión de Inventario**.
