SELECT 
produtos.nome,
sum(pedidos.quantidade)

FROM produtos
inner join pedidos
on produtos.id = pedidos.produto_id

group by produtos.nome
order by sum(pedidos.quantidade) desc
