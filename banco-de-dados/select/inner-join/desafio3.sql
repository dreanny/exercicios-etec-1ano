SELECT 
clientes.nome,
produtos.nome

FROM clientes
left join pedidos
on clientes.id = pedidos.cliente_id
left join produtos
on pedidos.produto_id = produtos.id

order by clientes.nome asc;
