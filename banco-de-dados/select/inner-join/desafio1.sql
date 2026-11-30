SELECT
clientes.nome as clientes, 
produtos.nome as produtos, 
pedidos.quantidade * produtos.preco as valor_pedido

from clientes
INNER JOIN pedidos
on clientes.id = pedidos.cliente_id
INNER JOIN produtos
on pedidos.produto_id = produtos.id

where cidade = 'Campinas'

order by valor_pedido desc;
