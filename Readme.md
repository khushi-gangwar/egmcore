# EGM Core Module (CLI-Based, Logic Only)

## Overview
This project is a minimal **EGM (Electronic Gaming Machine) Core Module** implemented as a
CLI-based C# application. It demonstrates **state-driven machine control**, **safe updates
with rollback**, **device monitoring**, **maintenance handling**, and **audited operational
changes**.

The focus is on **robustness, determinism, and safety**, not UI.

---

## Prerequisites
- .NET 7 SDK or later
- Any OS capable of running .NET CLI

---

## How to Run
```bash
dotnet run

## Run Tests
```bash
dotnet test

## Example Command Sequence
status
start_game
signal door_open
status
device bill_validator ack off
status
os set-timezone Africa/Conakry
update ./update_pkg_v2.zip
status

