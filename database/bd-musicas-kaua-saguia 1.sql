-- CRIAR A MODELAGEM DO BANCO DE DADOS

-- VIEW QUE BUSQUE TODAS AS MÚSICAS POR ALBUM POR CANTOR/CANTORA/BANDA
create view vw_musicaAlbumCantor as
select m.nm_musica as Musicas,  a.nm_album as Albúm, c.nm_cantor as 'Cantor/Banda'
from cantor as c
inner join album as a
on c.cd_cantor = a.fk_cd_cantor
join musica as m
on a.cd_album = m.fk_cd_album
order by a.nm_album, m.nm_musica;

select * from vw_musicaalbumcantor
where Musicas like 'B%';

-- EXIBIR TODOS OS NOMES DOS ALBUNS POR ARTISTA
select c.nm_cantor as 'Cantor/Banda', a.nm_album as Albúm
from cantor as c
inner join album as a
on c.cd_cantor = a.fk_cd_cantor
order by c.nm_cantor;

-- EXIBIR TODOS OS ARTISTAS POR ORDEM DECRESCENTE
select nm_cantor from cantor
order by nm_cantor desc;

-- CRIAR UMA VIEW PARA EXIBIR QUANTOS ALBUNS EXISTEM DE CADA ANO CADASTRADO
create view vw_album_por_ano as
select ano_lancamento, count(cd_album) as 'Quantidade Albuns'
from album
group by ano_lancamento
order by ano_lancamento;

-- UTILIZANDO A VIEW LISTE TODOS OS ALBUNS LANÇADOS EM 2000

select * from vw_album_por_ano
where ano_lancamento = '2000';

-- CRIAR UMA VIEW QUE MOSTRE TODAS AS MÚSICAS LANÇADAS ANTES DO ANO 2000, A BANDA E O ÁLBUM A QUE PERTENCE
create view vw_musicasBf2000 as
select m.nm_musica as Música, c.nm_cantor as Cantor, a.nm_album as Album, a.ano_lancamento as 'Ano Lançamento'
from musica as m
join album as a
on a.cd_album = m.fk_cd_album
join cantor as c
on c.cd_cantor = a.fk_cd_cantor
where a.ano_lancamento < 2000
order by a.ano_lancamento;

select * from vw_musicasbf2000;

-- CRIAR UMA VIEW QUE MOSTRE TODAS AS BANDAS QUE TÊM ÁLBUNS LANÇADOS ANTES DE 1990 E TAMBÉM DEPOIS DE 2010
create view vw_banda20anos as
select c.nm_cantor as Cantor, a.nm_album as Álbum, a.ano_lancamento as 'Ano Lançamento'
from cantor as c
join album as a
on c.cd_cantor = a.fk_cd_cantor
where ano_lancamento < 1990 and ano_lancamento > 2010;

select * from vw_banda20anos;

-- CRIAR UMA VIEW QUE MOSTRE TODAS AS MÚSICAS QUE PERTENCEM A MAIS DE UM ALBUM
-- CRIAR UMA VIEW QUE MOSTRE TODAS AS MÚSICAS QUE FORAM GRAVADAS POR MAIS DE UMA BANDA/ARTISTA

-- Não dá para fazer, pois entre os relacionamentos das nossas tabelas, não há um relacionamento N:N