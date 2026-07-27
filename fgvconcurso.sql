--
-- PostgreSQL database dump
--

\restrict lAMGV8PkSzOlcnRA8i9qGaAMMG0K8PKrDLanvl0GvLnyEwmyzuTV8wd9opzIw8o

-- Dumped from database version 18.1
-- Dumped by pg_dump version 18.1

-- Started on 2026-07-26 21:19:42

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- TOC entry 4 (class 2615 OID 2200)
-- Name: public; Type: SCHEMA; Schema: -; Owner: pg_database_owner
--

CREATE SCHEMA public;


ALTER SCHEMA public OWNER TO pg_database_owner;

--
-- TOC entry 4948 (class 0 OID 0)
-- Dependencies: 4
-- Name: SCHEMA public; Type: COMMENT; Schema: -; Owner: pg_database_owner
--

COMMENT ON SCHEMA public IS 'standard public schema';


SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 222 (class 1259 OID 16745)
-- Name: tb_concurso; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.tb_concurso (
    id_concurso integer NOT NULL,
    nome character varying(100) NOT NULL,
    dt_abertura timestamp without time zone CONSTRAINT tb_concurso_dt_abetura_not_null NOT NULL,
    dt_fechamento timestamp without time zone,
    endereco_id integer
);


ALTER TABLE public.tb_concurso OWNER TO postgres;

--
-- TOC entry 221 (class 1259 OID 16744)
-- Name: tb_concurso_id_concurso_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.tb_concurso_id_concurso_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.tb_concurso_id_concurso_seq OWNER TO postgres;

--
-- TOC entry 4949 (class 0 OID 0)
-- Dependencies: 221
-- Name: tb_concurso_id_concurso_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.tb_concurso_id_concurso_seq OWNED BY public.tb_concurso.id_concurso;


--
-- TOC entry 220 (class 1259 OID 16736)
-- Name: tb_endereco; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.tb_endereco (
    id_endereco integer NOT NULL,
    logradouro character varying(150) NOT NULL,
    numero character varying(10),
    complemento character varying(30)
);


ALTER TABLE public.tb_endereco OWNER TO postgres;

--
-- TOC entry 219 (class 1259 OID 16735)
-- Name: tb_endereco_id_endereco_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.tb_endereco_id_endereco_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.tb_endereco_id_endereco_seq OWNER TO postgres;

--
-- TOC entry 4950 (class 0 OID 0)
-- Dependencies: 219
-- Name: tb_endereco_id_endereco_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.tb_endereco_id_endereco_seq OWNED BY public.tb_endereco.id_endereco;


--
-- TOC entry 226 (class 1259 OID 24927)
-- Name: tb_inscricao; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.tb_inscricao (
    id_inscricao integer NOT NULL,
    usuario_id integer CONSTRAINT tb_inscricao_id_usuario_not_null NOT NULL,
    concurso_id integer CONSTRAINT tb_inscricao_id_concurso_not_null NOT NULL,
    paga boolean DEFAULT false
);


ALTER TABLE public.tb_inscricao OWNER TO postgres;

--
-- TOC entry 225 (class 1259 OID 24926)
-- Name: tb_inscricao_id_inscricao_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.tb_inscricao_id_inscricao_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.tb_inscricao_id_inscricao_seq OWNER TO postgres;

--
-- TOC entry 4951 (class 0 OID 0)
-- Dependencies: 225
-- Name: tb_inscricao_id_inscricao_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.tb_inscricao_id_inscricao_seq OWNED BY public.tb_inscricao.id_inscricao;


--
-- TOC entry 224 (class 1259 OID 16760)
-- Name: tb_usuario; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.tb_usuario (
    id_usuario integer NOT NULL,
    nome character varying(100) NOT NULL,
    cpf character varying(11) NOT NULL,
    dt_nascimento timestamp without time zone,
    email character varying(50) NOT NULL
);


ALTER TABLE public.tb_usuario OWNER TO postgres;

--
-- TOC entry 223 (class 1259 OID 16759)
-- Name: tb_usuario_id_usuario_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.tb_usuario_id_usuario_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.tb_usuario_id_usuario_seq OWNER TO postgres;

--
-- TOC entry 4952 (class 0 OID 0)
-- Dependencies: 223
-- Name: tb_usuario_id_usuario_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.tb_usuario_id_usuario_seq OWNED BY public.tb_usuario.id_usuario;


--
-- TOC entry 4771 (class 2604 OID 16748)
-- Name: tb_concurso id_concurso; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.tb_concurso ALTER COLUMN id_concurso SET DEFAULT nextval('public.tb_concurso_id_concurso_seq'::regclass);


--
-- TOC entry 4770 (class 2604 OID 16739)
-- Name: tb_endereco id_endereco; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.tb_endereco ALTER COLUMN id_endereco SET DEFAULT nextval('public.tb_endereco_id_endereco_seq'::regclass);


--
-- TOC entry 4773 (class 2604 OID 24930)
-- Name: tb_inscricao id_inscricao; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.tb_inscricao ALTER COLUMN id_inscricao SET DEFAULT nextval('public.tb_inscricao_id_inscricao_seq'::regclass);


--
-- TOC entry 4772 (class 2604 OID 16763)
-- Name: tb_usuario id_usuario; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.tb_usuario ALTER COLUMN id_usuario SET DEFAULT nextval('public.tb_usuario_id_usuario_seq'::regclass);


--
-- TOC entry 4938 (class 0 OID 16745)
-- Dependencies: 222
-- Data for Name: tb_concurso; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.tb_concurso (id_concurso, nome, dt_abertura, dt_fechamento, endereco_id) FROM stdin;
1	Concurso Unificado da Prefeitura de Rio Claro	2026-02-10 00:00:00	2026-03-12 00:00:00	1
2	Processo Seletivo Administrativo - IPREMAN	2026-04-05 00:00:00	2026-04-30 00:00:00	2
3	Concurso Nacional da Agência de Modernização Administrativa (ANAM)	2026-07-26 00:00:00	2026-10-26 00:00:00	3
\.


--
-- TOC entry 4936 (class 0 OID 16736)
-- Dependencies: 220
-- Data for Name: tb_endereco; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.tb_endereco (id_endereco, logradouro, numero, complemento) FROM stdin;
1	Avenida Doutor Tancredo Neves	1420	Bloco B
2	Rua Quinze de Novembro	45	Sala 302 - Edifício Real
3	Avenida Paulista	1200	Bloco B, Sala 402
4	Rua das Flores	45	Piso 2, Galeria Oeste
5	Alameda dos Cientistas	3500	Pavilhão C, Espaço Co-working
\.


--
-- TOC entry 4942 (class 0 OID 24927)
-- Dependencies: 226
-- Data for Name: tb_inscricao; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.tb_inscricao (id_inscricao, usuario_id, concurso_id, paga) FROM stdin;
2	1	3	f
\.


--
-- TOC entry 4940 (class 0 OID 16760)
-- Dependencies: 224
-- Data for Name: tb_usuario; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.tb_usuario (id_usuario, nome, cpf, dt_nascimento, email) FROM stdin;
1	Jonh Doe	28418325038	1985-07-26 00:00:00	jonhdoe@email.com
\.


--
-- TOC entry 4953 (class 0 OID 0)
-- Dependencies: 221
-- Name: tb_concurso_id_concurso_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.tb_concurso_id_concurso_seq', 3, true);


--
-- TOC entry 4954 (class 0 OID 0)
-- Dependencies: 219
-- Name: tb_endereco_id_endereco_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.tb_endereco_id_endereco_seq', 5, true);


--
-- TOC entry 4955 (class 0 OID 0)
-- Dependencies: 225
-- Name: tb_inscricao_id_inscricao_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.tb_inscricao_id_inscricao_seq', 2, true);


--
-- TOC entry 4956 (class 0 OID 0)
-- Dependencies: 223
-- Name: tb_usuario_id_usuario_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.tb_usuario_id_usuario_seq', 1, true);


--
-- TOC entry 4778 (class 2606 OID 16753)
-- Name: tb_concurso tb_concurso_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.tb_concurso
    ADD CONSTRAINT tb_concurso_pkey PRIMARY KEY (id_concurso);


--
-- TOC entry 4776 (class 2606 OID 16743)
-- Name: tb_endereco tb_endereco_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.tb_endereco
    ADD CONSTRAINT tb_endereco_pkey PRIMARY KEY (id_endereco);


--
-- TOC entry 4784 (class 2606 OID 24935)
-- Name: tb_inscricao tb_inscricao_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.tb_inscricao
    ADD CONSTRAINT tb_inscricao_pkey PRIMARY KEY (id_inscricao);


--
-- TOC entry 4780 (class 2606 OID 16771)
-- Name: tb_usuario tb_usuario_cpf_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.tb_usuario
    ADD CONSTRAINT tb_usuario_cpf_key UNIQUE (cpf);


--
-- TOC entry 4782 (class 2606 OID 16769)
-- Name: tb_usuario tb_usuario_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.tb_usuario
    ADD CONSTRAINT tb_usuario_pkey PRIMARY KEY (id_usuario);


--
-- TOC entry 4786 (class 2606 OID 24941)
-- Name: tb_inscricao fk_concurso; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.tb_inscricao
    ADD CONSTRAINT fk_concurso FOREIGN KEY (concurso_id) REFERENCES public.tb_concurso(id_concurso);


--
-- TOC entry 4785 (class 2606 OID 16754)
-- Name: tb_concurso fk_endereco; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.tb_concurso
    ADD CONSTRAINT fk_endereco FOREIGN KEY (endereco_id) REFERENCES public.tb_endereco(id_endereco);


--
-- TOC entry 4787 (class 2606 OID 24936)
-- Name: tb_inscricao fk_usuario; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.tb_inscricao
    ADD CONSTRAINT fk_usuario FOREIGN KEY (usuario_id) REFERENCES public.tb_usuario(id_usuario);


-- Completed on 2026-07-26 21:19:43

--
-- PostgreSQL database dump complete
--

\unrestrict lAMGV8PkSzOlcnRA8i9qGaAMMG0K8PKrDLanvl0GvLnyEwmyzuTV8wd9opzIw8o

