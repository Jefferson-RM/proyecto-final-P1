if db_id('peliculasfavoritas') is null
    create database peliculasfavoritas;
go

use peliculasfavoritas;
go

if object_id('valoraciones', 'u') is not null drop table valoraciones;
if object_id('peliculas', 'u') is not null drop table peliculas;
if object_id('generos', 'u')is not null drop table generos;
go

create table generos (
    id int identity(1,1) not null,
    nombre nvarchar(50)not null,
    constraint pk_generos primary key (id),
    constraint uq_generos_nombre unique (nombre)
);
go 

create table peliculas (
    id int identity(1,1) not null,
    titulo nvarchar(150) not null,
    director nvarchar(100) not null,
    anio int not null,
    idgenero int not null,
    constraint pk_peliculas primary key (id),
    constraint uq_peliculas_titulo unique (titulo),
    constraint ck_peliculas_anio check (anio >= 1888),
    constraint fk_peliculas_generos foreign key (idgenero) references generos (id)
);
go

create table valoraciones (
    id int identity(1,1) not null,
    idpelicula int not null,
    puntuacion int not null,
    comentario nvarchar(300) not null
    constraint df_valoraciones_comentario default '',
    constraint pk_valoraciones primary key (id),
    constraint uq_valoraciones_pelicula unique (idpelicula),
    constraint ck_valoraciones_puntuacion check (puntuacion between 1 and 10),
    constraint fk_valoraciones_peliculas foreign key (idpelicula)
    references peliculas (id) on delete cascade
);
go

insert into generos (nombre) values
    (N'Acción'),
    (N'Comedia'),
    (N'Drama'),
    (N'Ciencia ficción'),
    (N'Terror');
go

insert into peliculas (titulo, director, anio, idgenero) values
    (N'Matrix',N'Lana y Lilly Wachowski', 1999, 4),
    (N'Titanic',N'James Cameron',1997, 3),
    (N'El Padrino',N'Francis Ford Coppola',1972, 3);
go

insert into valoraciones (idpelicula, puntuacion, comentario)
select p.id, v.puntuacion, v.comentario
from (values
        (N'Matrix',9,  N'Clásico de ciencia ficción'),
        (N'Titanic',8,  N''),
        (N'El Padrino', 10, N'Obra maestra')
     ) as v (titulo, puntuacion, comentario)
inner join peliculas p on p.titulo = v.titulo;
go

select * from generos;

select p.id, p.titulo, p.director, p.anio,
g.nombre as genero, v.puntuacion, v.comentario
from peliculas p
inner join generos g on g.id = p.idgenero
inner join valoraciones v on v.idpelicula = p.id;
go