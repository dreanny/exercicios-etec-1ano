SELECT 
clientes.cidade,
produtos.categoria,
sum(pedidos.quantidade * produtos.preco) as total_gasto
FROM
clientes
inner join pedidos
on clientes.id = pedidos.cliente_id
INNER JOIN produtos
on pedidos.produto_id = produtos.id

group by clientes.cidade, produtos.categoria
order by total_gasto desc;
