# Курсовой прооект по .NET

## Приложение по обработке базы данных Sqlite, с графическим интерфейсом
Программа сделана на .NET10\
В качетсве IDE использована Microsoft Visual Studio 2026\
Графический интерфейс сделан с помощью WPF

### Использованны следующие NuGet пакеты:

* Bogus от Brian Chavez, для генерирование случайных данных для базы данных
* Extended.WPF.Toolkit от Xceed, для допольнительных элементов WPF
* Microsoft.EntityFrameworkCore.Sqlite, для работы с базой данных Sqlite
* NReco.VideoInfo от Vitalii Fedorchenko, для получения допольнительной информации о файлах mp4
#### Также использовано расширение EF Core Power Tools от ErikEJдля импорта базы данных SqlServer и формирование классов сущностей таблиц, а также их контекста

## В качестве темы для базы данных было выбрано Видеонаблюдение
### Таблицы базы данных:

### Records - записи с камер наблюдения
| Название столбца  | Тип данных    | Атрибуты                           | 
| ----------------  |-------------- | :---------------------------------:|
| Id                | int           | PRIMARY KEY, IDENTITY(1,1)         |
| DeviceId          | int           | FOREIGN KEY REFERENCES Devices(Id) |
| UserId            | int           | FOREIGN KEY REFERENCES Users(Id)   |
| RecordStartTime   | DateTime      |                                    |
| RecordEndTime     | DateTime      |                                    |
| RecordFilePath    | string        |                                    |

### Devices - камеры наблюдения
| Название столбца  | Тип данных    | Атрибуты                                 | 
| ----------------  |-------------- | :---------------------------------:      |
| Id                | int           | PRIMARY KEY, IDENTITY(1,1)               |
| ManufacturerId    | int           | FOREIGN KEY REFERENCES Manufacturers(Id) |
| LocationId        | int           | FOREIGN KEY REFERENCES Locations(Id)     |
| DeviceName        | string        |                                          |

### Users - пользователи
| Название столбца  | Тип данных    | Атрибуты                           | 
| ----------------  | ------------- | :---------------------------------:|
| Id                | int           | PRIMARY KEY, IDENTITY(1,1)         |
| UserName          | string        |                                    |

### Manufacturers - производители камер
| Название столбца  | Тип данных    | Атрибуты                           | 
| ----------------  | ------------- | :---------------------------------:|
| Id                | int           | PRIMARY KEY, IDENTITY(1,1)         |
| ManufacturerName  | string        |                                    |

### Location - местоположение камер
| Название столбца  | Тип данных    | Атрибуты                           | 
| ----------------  | ------------- | :---------------------------------:|
| Id                | int           | PRIMARY KEY, IDENTITY(1,1)         |
| LocationName      | string        |                                    |

## Возможности программы:
* Отображение содержание таблиц
* Редактирование всех таблиц
    * Добавление новых элементов
    * Удаление элементов
    * Изменение существующих элементов
