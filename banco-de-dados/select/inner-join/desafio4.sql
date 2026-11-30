SELECT 
clientes.nome,
max(pedidos.quantidade * produtos.preco) as valor
FROM clientes
inner join pedidos
on clientes.id = pedidos.cliente_id
inner join produtos
on pedidos.produto_id = produtos.id

group by clientes.nome
order by valor desc
