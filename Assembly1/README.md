# Dynamic Plugin Loader

## Overview

A C#/.NET WPF application designed to discover and load plugins at runtime. Using reflection and custom attributes, the application aims to let users explore plugin types, create objects and invoke methods through a graphical interface, without knowing the plugin types at compile time.

## Implemented Features

- Automatic detection and loading of DLLs from an automatically created and monitored `Plugins` directory.
- Reflection-based discovery of types marked with a custom attribute defined in a separate project.
- Extraction of type metadata, public methods, constructors and their parameters.
- Basic WPF interface with MVVM-based separation of views, view models, services and stores.
- Basic variable store with support for adding, displaying and removing entries for `int`, `double`, `string` and `bool`.
- Sample libraries for testing plugin discovery, including an assembly without the custom attribute.

## Missing or Incomplete Features

- Complete display of plugin type names and descriptions.
- Argument selection from the variable store and execution of constructors and methods.
- Storage of method return values.

## Project Status

This project was created as exam preparation. Due to limited preparation time, the focus was on building the core application structure and implementing plugin discovery rather than completing every feature.

Development was not continued after the exam for time reasons and the project had served its intended educational purpose.
