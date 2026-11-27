# Cuentas Claras — App de gastos compartidos

> Nombre provisorio, cambialo cuando quieras.

App para llevar los gastos de un mes, en pareja o en grupo. Cada persona crea su cuenta y sus **grupos**: individuales para lo que gasta por su cuenta (ej. `Rodrigo Diciembre`) o grupales para lo que se comparte (ej. `Gastos Diciembre`, invitando a la otra persona por link). La app muestra **quién le debe a quién y cuánto**, y se salda a fin de mes. Moneda: pesos argentinos (ARS).

> Proyecto personal para aprender .NET de punta a punta. Regla del proyecto: el código lo escribo yo; la IA solo para explicar errores y revisar lo que ya escribí.

---

## 1. Alcance

### La idea en 3 frases

1. Cada uno crea su **cuenta de usuario**.
2. Crea sus grupos: **individuales** (solo míos) o **grupales** (invitás a otra persona con cuenta mediante un link que se puede compartir por WhatsApp).
3. **Regla de oro:** un gasto vive en **un** grupo y se divide solo entre los miembros de ese grupo. Si es tuyo, va a tu grupo individual; si es de todos, va al grupo grupal.

### Pantallas

- **Grupo individual:** "Mis gastos" y el "Gasto total" del mes.
- **Grupo grupal:** siempre "quién le debe a quién y cuánto". Al registrar un pago ("A le pagó X a B"), el saldo baja hasta quedar en cero.
- Solo los miembros de un grupo pueden verlo y modificarlo.

### MVP (versión 1)

- Registro y login con JWT (cada uno su usuario).
- Crear grupos con opción de que sean **individuales o grupales**.
- Invitar a otra persona a un grupo grupal por **link de invitación** (requiere cuenta activa).
- Cargar gastos: quién pagó, monto, descripción, fecha y entre quiénes se divide.
- División equitativa (default) y división con montos personalizados.
- Balance del grupo: saldo neto por persona y lista simplificada de "A le debe X a B".
- Registrar pagos de saldado hasta dejar todos los saldos en cero.
- Frontend en React para usarlo desde el celular.

### Fuera de alcance (por ahora)

Multi-moneda, adjuntar tickets, notificaciones, categorías avanzadas, exportar a Excel, app móvil nativa.

---

## 2. Stack

| Capa | Tecnología |
| --- | --- |
| Backend | .NET 10, ASP.NET Core Web API con **Controllers** |
| Datos | Entity Framework Core + PostgreSQL (local, en el equipo) |
| Auth | JWT Bearer + BCrypt.Net |
| Validación | FluentValidation |
| Tests | xUnit |
| Frontend | React + TypeScript + Vite |
| Infra | GitHub Actions; Docker Compose (al final del proyecto) |

Arrancá simple: **un solo proyecto con carpetas** (`Controllers`, `Models`, `Data`, `Services`) más un proyecto de tests. Si más adelante sentís que hace falta separar en capas, lo refactorizás con un motivo concreto.

---

## 3. Modelo de datos

Convención: **identificadores de código en inglés**; interfaz y comentarios en español.

| Entidad | Campos principales |
| --- | --- |
| `User` | Id, Name, Email (único), PasswordHash |
| `Group` | Id, Name, Type (pendiente: ¿se guarda o se deriva?), CreatedById, CreatedAt |
| `GroupMember` | GroupId, UserId |
| `Expense` | Id, GroupId, PaidById, Description, Amount (`decimal`), Date |
| `ExpenseSplit` | Id, ExpenseId, UserId, Amount (lo que le corresponde pagar a esa persona) |
| `Payment` | Id, GroupId, FromUserId, ToUserId, Amount, Date |

Reglas:

- Dinero siempre en `decimal` (nunca `double` ni `float`).
- La suma de los `ExpenseSplit` de un gasto debe ser igual al `Monto` del gasto.
- Un gasto solo puede involucrar a miembros del grupo.
- Un gasto **no** tiene campo "compartido": lo decide el grupo en el que se carga.
- La invitación por link es solo una forma de llegar al grupo; el formato del link (id del grupo o token aleatorio) se define el día que se implementa.

---

## 4. Endpoints

| Método | Ruta | Qué hace |
| --- | --- | --- |
| POST | `/api/auth/register` | Crea usuario |
| POST | `/api/auth/login` | Devuelve JWT |
| GET | `/api/groups` | Mis grupos |
| POST | `/api/groups` | Crea grupo (individual o grupal) |
| POST | `/api/groups/{id}/join` | Se une al grupo desde el link de invitación |
| POST | `/api/groups/{id}/members` | Agrega miembro |
| GET | `/api/groups/{id}/expenses` | Lista gastos |
| POST | `/api/groups/{id}/expenses` | Carga gasto |
| PUT / DELETE | `/api/groups/{id}/expenses/{expenseId}` | Edita o borra gasto |
| GET | `/api/groups/{id}/balance` | Saldos y deudas simplificadas |
| POST | `/api/groups/{id}/payments` | Registra un pago de saldado |

---

## 5. La lógica central: el balance

Esta es la parte que más vale la pena entender y poder explicar en una entrevista.

1. Para cada persona: `saldo = total pagado − total que le corresponde`.
   - Saldo positivo: le deben plata. Saldo negativo: debe plata.
   - Los `Payment` ajustan los saldos (quien paga suma, quien recibe resta).
2. Simplificación: tomar el mayor deudor y el mayor acreedor, cruzarlos por el menor de los dos montos, repetir hasta que todos queden en cero.

Ejemplo con dos personas: A pagó 700.000 y B pagó 100.000, total 800.000, a 400.000 cada una.
A: 700.000 − 400.000 = **+300.000**. B: 100.000 − 400.000 = **−300.000**.
Resultado: **B le debe 300.000 a A**.

División equitativa con centavos sobrantes: repartir con `decimal` y asignar el resto a la primera persona, de modo que la suma siempre cierre exacta.

### Tests obligatorios (xUnit)

- Dos personas con el ejemplo de arriba.
- Tres personas con gastos cruzados.
- División equitativa que no es exacta (ej. 100 entre 3).
- Grupo ya saldado: balance en cero.
- Pago parcial que reduce la deuda.
- Grupo individual: gasto total = suma de sus gastos.

---

## 6. Estructura del repo

```
Cuentas-claras/
├── Cuentas-claras.slnx
├── Cuentas-claras/
│   ├── Controllers/        # endpoints (Día 3)
│   ├── Models/             # entidades (Día 2)
│   ├── Data/               # DbContext y migraciones (Día 2)
│   ├── Services/           # BalanceService, etc. (Día 4)
│   ├── Program.cs
│   └── appsettings.json
├── tests/                  # proyecto de tests xUnit (Día 4)
├── docs/
│   └── diario.md           # bitácora de aprendizaje
├── .gitignore
└── README.md
```

---

## 7. Hoja de ruta

### Día 1 — Setup ✅ (hecho)

- [x] Solución y proyecto API con Controllers creados en Visual Studio.
- [x] `.gitignore` y primeros commits.
- [x] Nombres unificados: `Cuentas-claras`.
- [ ] Crear el repo en GitHub y hacer push.
- [ ] Crear `docs/diario.md` y escribir las 3 líneas del día.

### Semana 1 — Backend núcleo

- [ ] **Día 2:** paquetes de EF Core + Npgsql, entidades `User`, `Group`, `GroupMember`, `DbContext`, primera migración contra PostgreSQL local. CRUD de grupos y miembros (sin auth todavía).
- [ ] **Día 3:** `Expense` y `ExpenseSplit`. Cargar gasto con división equitativa.
- [ ] **Día 4:** proyecto de tests xUnit, `BalanceService` con el algoritmo de la sección 5 y sus tests. Endpoint de balance.
- [ ] **Día 5:** `Payment`, división personalizada, invitación por link, validaciones con FluentValidation y manejo de errores con respuestas consistentes.

### Semana 2 — Seguridad y calidad

- [ ] **Día 6:** registro y login con JWT y BCrypt.
- [ ] **Día 7:** autorización: solo los miembros acceden a su grupo.
- [ ] **Día 8:** OpenAPI/Scalar, Dockerfile de la API y `docker compose up` que levanta todo.
- [ ] **Día 9:** GitHub Actions: build y tests en cada push.
- [ ] **Día 10:** colchón: refactor, completar tests, ordenar el README.

### Semana 3 — Frontend y cierre

- [ ] **Día 11:** Vite + React + TypeScript, pantalla de login.
- [ ] **Día 12:** lista de grupos y creación (individual / grupal).
- [ ] **Día 13:** vista de grupo: listado de gastos y formulario para cargar.
- [ ] **Día 14:** vista de balance ("quién le debe a quién") y registro de pagos.
- [ ] **Día 15:** probarlo con uso real, pulir, capturas en el README, deploy opcional.

---

## 8. Reglas para aprender de verdad

1. **Escribí el código vos.** Usá IA para entender un error o para que revise lo que ya escribiste, no para generar features enteras.
2. **Un commit por cambio con sentido**, con mensaje claro. Se ve en el historial cómo trabajás.
3. **Cierre diario en `docs/diario.md`:** qué hice, qué no entendí, qué sigue. Lo que no entendiste va primero a la lista de mañana.
4. **Antes de pasar a la siguiente fase,** explicá en voz alta (o por escrito) cómo funciona lo que acabás de hacer. Si no podés explicarlo, repetilo.
5. **No avances con tests en rojo.**

---

## 9. Definición de terminado

- [ ] `docker compose up` levanta base, API y frontend.
- [ ] Puedo crear un grupo del mes, cargar gastos y ver quién le debe a quién.
- [ ] Los tests del balance pasan en CI.
- [ ] El README tiene capturas, cómo correrlo y las decisiones técnicas principales.
- [ ] Puedo explicar cada parte del código en una entrevista.

---

## 10. Cómo correrlo

```bash
git clone <url-del-repo>
cd Cuentas-claras
dotnet build
dotnet run --project Cuentas-claras
```

La API queda en `http://localhost:5108` (y `https://localhost:7007`).

- **Base de datos:** pendiente hasta el Día 2 — hay PostgreSQL 16 (puerto 5432) y 18 (puerto 5433) instalados; falta definir a cuál conectarnos y con qué credenciales.
- **Documentación OpenAPI:** se agrega en el Día 8.
- **Frontend:** se crea en la Semana 3.
