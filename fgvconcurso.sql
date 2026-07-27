CREATE TABLE tb_concurso (
    id_concurso serial primary key,
    nome varchar(100) NOT NULL,
    dt_abertura timestamp,
    dt_fechamento timestamp,
    endereco_id integer
);


CREATE TABLE tb_endereco (
    id_endereco serial primary key,
    logradouro varchar(150) NOT NULL,
    numero varchar(10),
    complemento varchar(30)
);

CREATE TABLE tb_usuario (
    id_usuario serial primary key,
    nome varchar(100) NOT NULL,
    cpf  varchar(11) NOT NULL,
    dt_nascimento timestamp,
    email varchar(50) NOT NULL
);

CREATE TABLE tb_inscricao (
    id_inscricao serial primary key,
    usuario_id int,
    concurso_id int,
    paga boolean DEFAULT false,
	constraint fk_usuario foreign key (usuario_id) references tb_usuario(id_usuario),
	constraint fk_concurso foreign key (concurso_id) references tb_concurso(id_concurso)
);


insert into tb_endereco (logradouro, numero, complemento) values ( 'Avenida Doutor Tancredo Neves',	'1420',	'Bloco B');
insert into tb_endereco (logradouro, numero, complemento) values ( 'Rua Quinze de Novembro', '45',	'Sala 302 - Edifício Real');
insert into tb_endereco (logradouro, numero, complemento) values ( 'Avenida Paulista',	'1200',	'Bloco B, Sala 402');
insert into tb_endereco (logradouro, numero, complemento) values ( 'Rua Quinze de Novembro', '45',	'Sala 302 - Edifício Real');
insert into tb_endereco (logradouro, numero, complemento) values ( 'Rua das Flores',	'45',	'Piso 2, Galeria Oeste');


insert into tb_concurso (nome, dt_abertura, dt_fechamento, endereco_id) values ( 'Concurso Unificado da Prefeitura de Rio Claro', '2026-02-10 00:00:00', '2026-03-12 00:00:00', 1);
insert into tb_concurso (nome, dt_abertura, dt_fechamento, endereco_id) values ( 'Processo Seletivo Administrativo - IPREMAN', '2026-04-05 00:00:00', '2026-04-30 00:00:00', 2);
insert into tb_concurso (nome, dt_abertura, dt_fechamento, endereco_id) values ( 'Concurso Nacional da Agência de Modernização Administrativa (ANAM)', '2026-07-26 00:00:00', '2026-10-26 00:00:00', 3);



insert into tb_usuario (nome, cpf, dt_nascimento, email) values ( 'Jonh Doe', 	'28418325038',	'1985-07-26 00:00:00',	'jonhdoe@email.com');


insert into tb_inscricao (usuario_id, concurso_id, paga) values ( 1, 3, false );




