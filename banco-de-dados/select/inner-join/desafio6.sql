select c.cidade AS cidade,
pr.categoria as categoria,
COUNT(p.id) as pedidos,
sum(p.quantidade) as itens,
SUM(p.quantidade * pr.preco) as total_gasto
 
from pedidos p
inner join clientes c
on p.cliente_id = c.id
inner join produtos pr
on p.produto_id = pr.id

where p.data_pedido >= '2026-08-11'
and pr.nome not like 't%'

group by c.cidade, pr.categoria

having SUM(p.quantidade * pr.preco) > 100

order by total_gasto desc

limit 2;
