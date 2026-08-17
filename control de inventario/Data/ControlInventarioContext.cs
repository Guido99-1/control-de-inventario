using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using control_de_inventario.Data.Entities;

namespace control_de_inventario.Data;

public partial class ControlInventarioContext : DbContext
{
    public ControlInventarioContext(DbContextOptions<ControlInventarioContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CategoriasGasto> CategoriasGastos { get; set; }

    public virtual DbSet<CategoriasInsumo> CategoriasInsumos { get; set; }

    public virtual DbSet<CategoriasPlato> CategoriasPlatos { get; set; }

    public virtual DbSet<Compra> Compras { get; set; }

    public virtual DbSet<ConteosFisico> ConteosFisicos { get; set; }

    public virtual DbSet<DetalleCompra> DetalleCompras { get; set; }

    public virtual DbSet<DetalleConteoFisico> DetalleConteoFisicos { get; set; }

    public virtual DbSet<DetallePedido> DetallePedidos { get; set; }

    public virtual DbSet<Gasto> Gastos { get; set; }

    public virtual DbSet<InventarioUbicacion> InventarioUbicacions { get; set; }

    public virtual DbSet<Lote> Lotes { get; set; }

    public virtual DbSet<Merma> Mermas { get; set; }

    public virtual DbSet<Mesa> Mesas { get; set; }

    public virtual DbSet<MovimientosInventario> MovimientosInventarios { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Pedido> Pedidos { get; set; }

    public virtual DbSet<Plato> Platos { get; set; }

    public virtual DbSet<PlatoIngrediente> PlatoIngredientes { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Proveedor> Proveedores { get; set; }

    public virtual DbSet<Turno> Turnos { get; set; }

    public virtual DbSet<TurnosCaja> TurnosCajas { get; set; }

    public virtual DbSet<UbicacionesAlmacenamiento> UbicacionesAlmacenamientos { get; set; }

    public virtual DbSet<UnidadMedida> UnidadesMedida { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<VwAlertasStockBajo> VwAlertasStockBajos { get; set; }

    public virtual DbSet<VwCostoPlato> VwCostoPlatos { get; set; }

    public virtual DbSet<VwEgresosDia> VwEgresosDia { get; set; }

    public virtual DbSet<VwIngresosDia> VwIngresosDia { get; set; }

    public virtual DbSet<VwResumenFinancieroDiario> VwResumenFinancieroDiarios { get; set; }

    public virtual DbSet<VwStockProduccion> VwStockProduccions { get; set; }

    public virtual DbSet<VwVentasPorTurno> VwVentasPorTurnos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CategoriasGasto>(entity =>
        {
            entity.HasKey(e => e.IdCategoriaGasto).HasName("PK__categori__E4DDFD196348A2C6");

            entity.ToTable("categorias_gasto");

            entity.Property(e => e.IdCategoriaGasto).HasColumnName("id_categoria_gasto");
            entity.Property(e => e.Nombre)
                .HasMaxLength(60)
                .HasColumnName("nombre");
            entity.Property(e => e.Tipo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<CategoriasInsumo>(entity =>
        {
            entity.HasKey(e => e.IdCategoriaInsumo).HasName("PK__categori__17A504CDE09CF3AF");

            entity.ToTable("categorias_insumo");

            entity.Property(e => e.IdCategoriaInsumo).HasColumnName("id_categoria_insumo");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.IdCategoriaPadre).HasColumnName("id_categoria_padre");
            entity.Property(e => e.Nombre)
                .HasMaxLength(80)
                .HasColumnName("nombre");

            entity.HasOne(d => d.IdCategoriaPadreNavigation).WithMany(p => p.InverseIdCategoriaPadreNavigation)
                .HasForeignKey(d => d.IdCategoriaPadre)
                .HasConstraintName("FK__categoria__id_ca__5629CD9C");
        });

        modelBuilder.Entity<CategoriasPlato>(entity =>
        {
            entity.HasKey(e => e.IdCategoriaPlato).HasName("PK__categori__37F746CB0E1F595E");

            entity.ToTable("categorias_plato");

            entity.Property(e => e.IdCategoriaPlato).HasColumnName("id_categoria_plato");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(60)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Compra>(entity =>
        {
            entity.HasKey(e => e.IdCompra).HasName("PK__compras__C4BAA60476A581C1");

            entity.ToTable("compras", tb => tb.HasTrigger("trg_generar_gasto_por_compra"));

            entity.Property(e => e.IdCompra).HasColumnName("id_compra");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("pendiente")
                .HasColumnName("estado");
            entity.Property(e => e.FechaCompra)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnName("fecha_compra");
            entity.Property(e => e.IdProveedor).HasColumnName("id_proveedor");
            entity.Property(e => e.IdUsuarioRegistro).HasColumnName("id_usuario_registro");
            entity.Property(e => e.Impuestos)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("impuestos");
            entity.Property(e => e.NumeroFactura)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("numero_factura");
            entity.Property(e => e.Subtotal)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("subtotal");
            entity.Property(e => e.Total)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("total");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Compras)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__compras__id_prov__00200768");

            entity.HasOne(d => d.IdUsuarioRegistroNavigation).WithMany(p => p.Compras)
                .HasForeignKey(d => d.IdUsuarioRegistro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__compras__id_usua__06CD04F7");
        });

        modelBuilder.Entity<ConteosFisico>(entity =>
        {
            entity.HasKey(e => e.IdConteo).HasName("PK__conteos___88AFD722A5815BE2");

            entity.ToTable("conteos_fisicos");

            entity.Property(e => e.IdConteo).HasColumnName("id_conteo");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("en_proceso")
                .HasColumnName("estado");
            entity.Property(e => e.FechaConteo)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnName("fecha_conteo");
            entity.Property(e => e.IdUbicacion).HasColumnName("id_ubicacion");
            entity.Property(e => e.IdUsuarioResponsable).HasColumnName("id_usuario_responsable");

            entity.HasOne(d => d.IdUbicacionNavigation).WithMany(p => p.ConteosFisicos)
                .HasForeignKey(d => d.IdUbicacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__conteos_f__id_ub__531856C7");

            entity.HasOne(d => d.IdUsuarioResponsableNavigation).WithMany(p => p.ConteosFisicos)
                .HasForeignKey(d => d.IdUsuarioResponsable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__conteos_f__id_us__540C7B00");
        });

        modelBuilder.Entity<DetalleCompra>(entity =>
        {
            entity.HasKey(e => e.IdDetalleCompra).HasName("PK__detalle___BD16E279626C9005");

            entity.ToTable("detalle_compras");

            entity.Property(e => e.IdDetalleCompra).HasColumnName("id_detalle_compra");
            entity.Property(e => e.CantidadPedida)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("cantidad_pedida");
            entity.Property(e => e.CantidadRecibida)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("cantidad_recibida");
            entity.Property(e => e.CostoUnitario)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("costo_unitario");
            entity.Property(e => e.IdCompra).HasColumnName("id_compra");
            entity.Property(e => e.IdLoteGenerado).HasColumnName("id_lote_generado");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Subtotal)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("subtotal");

            entity.HasOne(d => d.IdCompraNavigation).WithMany(p => p.DetalleCompras)
                .HasForeignKey(d => d.IdCompra)
                .HasConstraintName("FK__detalle_c__id_co__09A971A2");

            entity.HasOne(d => d.IdLoteGeneradoNavigation).WithMany(p => p.DetalleCompras)
                .HasForeignKey(d => d.IdLoteGenerado)
                .HasConstraintName("FK__detalle_c__id_lo__0C85DE4D");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.DetalleCompras)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__detalle_c__id_pr__0A9D95DB");
        });

        modelBuilder.Entity<DetalleConteoFisico>(entity =>
        {
            entity.HasKey(e => e.IdDetalleConteo).HasName("PK__detalle___9AA956A16B1B286B");

            entity.ToTable("detalle_conteo_fisico");

            entity.Property(e => e.IdDetalleConteo).HasColumnName("id_detalle_conteo");
            entity.Property(e => e.CantidadFisica)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("cantidad_fisica");
            entity.Property(e => e.CantidadSistema)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("cantidad_sistema");
            entity.Property(e => e.Diferencia)
                .HasComputedColumnSql("([cantidad_fisica]-[cantidad_sistema])", true)
                .HasColumnType("numeric(11, 2)")
                .HasColumnName("diferencia");
            entity.Property(e => e.IdConteo).HasColumnName("id_conteo");
            entity.Property(e => e.IdLote).HasColumnName("id_lote");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Observacion).HasColumnName("observacion");

            entity.HasOne(d => d.IdConteoNavigation).WithMany(p => p.DetalleConteoFisicos)
                .HasForeignKey(d => d.IdConteo)
                .HasConstraintName("FK__detalle_c__id_co__58D1301D");

            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.DetalleConteoFisicos)
                .HasForeignKey(d => d.IdLote)
                .HasConstraintName("FK__detalle_c__id_lo__5AB9788F");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.DetalleConteoFisicos)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__detalle_c__id_pr__59C55456");
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.HasKey(e => e.IdDetallePedido).HasName("PK__detalle___C08768CF634C9D02");

            entity.ToTable("detalle_pedido", tb => tb.HasTrigger("trg_descontar_stock_por_venta"));

            entity.HasIndex(e => e.IdPedido, "idx_detalle_pedido_pedido");

            entity.HasIndex(e => e.IdPlato, "idx_detalle_pedido_plato");

            entity.Property(e => e.IdDetallePedido).HasColumnName("id_detalle_pedido");
            entity.Property(e => e.Cantidad)
                .HasDefaultValue(1m)
                .HasColumnType("numeric(6, 2)")
                .HasColumnName("cantidad");
            entity.Property(e => e.EstadoItem)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("pendiente")
                .HasColumnName("estado_item");
            entity.Property(e => e.IdPedido).HasColumnName("id_pedido");
            entity.Property(e => e.IdPlato).HasColumnName("id_plato");
            entity.Property(e => e.IdUsuarioPrepara).HasColumnName("id_usuario_prepara");
            entity.Property(e => e.Observacion).HasColumnName("observacion");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.PrecioUnitario)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("precio_unitario");
            entity.Property(e => e.Subtotal)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("subtotal");

            entity.HasOne(d => d.IdPedidoNavigation).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.IdPedido)
                .HasConstraintName("FK__detalle_p__id_pe__32AB8735");

            entity.HasOne(d => d.IdPlatoNavigation).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.IdPlato)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__detalle_p__id_pl__339FAB6E");

            entity.HasOne(d => d.IdUsuarioPreparaNavigation).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.IdUsuarioPrepara)
                .HasConstraintName("FK__detalle_p__id_us__37703C52");
        });

        modelBuilder.Entity<Gasto>(entity =>
        {
            entity.HasKey(e => e.IdGasto).HasName("PK__gastos__ECB8FB8030BCF9C1");

            entity.ToTable("gastos");

            entity.HasIndex(e => e.IdCategoriaGasto, "idx_gastos_categoria");

            entity.HasIndex(e => e.FechaGasto, "idx_gastos_fecha");

            entity.Property(e => e.IdGasto).HasColumnName("id_gasto");
            entity.Property(e => e.ComprobanteUrl).HasColumnName("comprobante_url");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.FechaGasto)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnName("fecha_gasto");
            entity.Property(e => e.IdCategoriaGasto).HasColumnName("id_categoria_gasto");
            entity.Property(e => e.IdCompra).HasColumnName("id_compra");
            entity.Property(e => e.IdProveedor).HasColumnName("id_proveedor");
            entity.Property(e => e.IdUsuarioRegistro).HasColumnName("id_usuario_registro");
            entity.Property(e => e.MetodoPago)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("metodo_pago");
            entity.Property(e => e.Monto)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("monto");

            entity.HasOne(d => d.IdCategoriaGastoNavigation).WithMany(p => p.Gastos)
                .HasForeignKey(d => d.IdCategoriaGasto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__gastos__id_categ__4A8310C6");

            entity.HasOne(d => d.IdCompraNavigation).WithMany(p => p.Gastos)
                .HasForeignKey(d => d.IdCompra)
                .HasConstraintName("FK__gastos__id_compr__4D5F7D71");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Gastos)
                .HasForeignKey(d => d.IdProveedor)
                .HasConstraintName("FK__gastos__id_prove__4C6B5938");

            entity.HasOne(d => d.IdUsuarioRegistroNavigation).WithMany(p => p.Gastos)
                .HasForeignKey(d => d.IdUsuarioRegistro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__gastos__id_usuar__4F47C5E3");
        });

        modelBuilder.Entity<InventarioUbicacion>(entity =>
        {
            entity.HasKey(e => e.IdInventario).HasName("PK__inventar__013AEB51F4AEB86D");

            entity.ToTable("inventario_ubicacion");

            entity.HasIndex(e => e.IdProducto, "idx_inventario_producto");

            entity.HasIndex(e => new { e.IdProducto, e.IdUbicacion, e.IdLote }, "uq_inventario_producto_ubicacion_lote").IsUnique();

            entity.Property(e => e.IdInventario).HasColumnName("id_inventario");
            entity.Property(e => e.CantidadActual)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("cantidad_actual");
            entity.Property(e => e.FechaUltimaActualizacion)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_ultima_actualizacion");
            entity.Property(e => e.IdLote).HasColumnName("id_lote");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.IdUbicacion).HasColumnName("id_ubicacion");

            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.InventarioUbicacions)
                .HasForeignKey(d => d.IdLote)
                .HasConstraintName("FK__inventari__id_lo__7B5B524B");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.InventarioUbicacions)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__inventari__id_pr__797309D9");

            entity.HasOne(d => d.IdUbicacionNavigation).WithMany(p => p.InventarioUbicacions)
                .HasForeignKey(d => d.IdUbicacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__inventari__id_ub__7A672E12");
        });

        modelBuilder.Entity<Lote>(entity =>
        {
            entity.HasKey(e => e.IdLote).HasName("PK__lotes__9A0004862E4212FB");

            entity.ToTable("lotes");

            entity.HasIndex(e => e.FechaVencimiento, "idx_lotes_vencimiento");

            entity.Property(e => e.IdLote).HasColumnName("id_lote");
            entity.Property(e => e.CantidadActual)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("cantidad_actual");
            entity.Property(e => e.CantidadInicial)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("cantidad_inicial");
            entity.Property(e => e.CostoUnitario)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("costo_unitario");
            entity.Property(e => e.FechaFabricacion).HasColumnName("fecha_fabricacion");
            entity.Property(e => e.FechaIngreso)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_ingreso");
            entity.Property(e => e.FechaVencimiento).HasColumnName("fecha_vencimiento");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.IdProveedor).HasColumnName("id_proveedor");
            entity.Property(e => e.NumeroLote)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("numero_lote");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Lotes)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__lotes__id_produc__73BA3083");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Lotes)
                .HasForeignKey(d => d.IdProveedor)
                .HasConstraintName("FK__lotes__id_provee__74AE54BC");
        });

        modelBuilder.Entity<Merma>(entity =>
        {
            entity.HasKey(e => e.IdMerma).HasName("PK__mermas__5692DDF27FB19644");

            entity.ToTable("mermas");

            entity.Property(e => e.IdMerma).HasColumnName("id_merma");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.IdMovimiento).HasColumnName("id_movimiento");
            entity.Property(e => e.Motivo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("motivo");
            entity.Property(e => e.ValorPerdida)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("valor_perdida");

            entity.HasOne(d => d.IdMovimientoNavigation).WithMany(p => p.Mermas)
                .HasForeignKey(d => d.IdMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__mermas__id_movim__17F790F9");
        });

        modelBuilder.Entity<Mesa>(entity =>
        {
            entity.HasKey(e => e.IdMesa).HasName("PK__mesas__68A1E159FD2470BC");

            entity.ToTable("mesas");

            entity.Property(e => e.IdMesa).HasColumnName("id_mesa");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Capacidad)
                .HasDefaultValue(4)
                .HasColumnName("capacidad");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("libre")
                .HasColumnName("estado");
            entity.Property(e => e.Numero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("numero");
            entity.Property(e => e.Zona)
                .HasMaxLength(40)
                .HasColumnName("zona");
        });

        modelBuilder.Entity<MovimientosInventario>(entity =>
        {
            entity.HasKey(e => e.IdMovimiento).HasName("PK__movimien__2A071C245DDFEAF7");

            entity.ToTable("movimientos_inventario");

            entity.HasIndex(e => e.FechaMovimiento, "idx_movimientos_fecha");

            entity.HasIndex(e => e.IdProducto, "idx_movimientos_producto");

            entity.Property(e => e.IdMovimiento).HasColumnName("id_movimiento");
            entity.Property(e => e.Cantidad)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("cantidad");
            entity.Property(e => e.CostoUnitario)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("costo_unitario");
            entity.Property(e => e.FechaMovimiento)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_movimiento");
            entity.Property(e => e.IdLote).HasColumnName("id_lote");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.IdReferencia).HasColumnName("id_referencia");
            entity.Property(e => e.IdUbicacionDestino).HasColumnName("id_ubicacion_destino");
            entity.Property(e => e.IdUbicacionOrigen).HasColumnName("id_ubicacion_origen");
            entity.Property(e => e.IdUsuarioResponsable).HasColumnName("id_usuario_responsable");
            entity.Property(e => e.Observacion).HasColumnName("observacion");
            entity.Property(e => e.TipoMovimiento)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("tipo_movimiento");

            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdLote)
                .HasConstraintName("FK__movimient__id_lo__10566F31");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__movimient__id_pr__0F624AF8");

            entity.HasOne(d => d.IdUbicacionDestinoNavigation).WithMany(p => p.MovimientosInventarioIdUbicacionDestinoNavigations)
                .HasForeignKey(d => d.IdUbicacionDestino)
                .HasConstraintName("FK__movimient__id_ub__123EB7A3");

            entity.HasOne(d => d.IdUbicacionOrigenNavigation).WithMany(p => p.MovimientosInventarioIdUbicacionOrigenNavigations)
                .HasForeignKey(d => d.IdUbicacionOrigen)
                .HasConstraintName("FK__movimient__id_ub__114A936A");

            entity.HasOne(d => d.IdUsuarioResponsableNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdUsuarioResponsable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__movimient__id_us__151B244E");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("PK__pagos__0941B07480EDF4A3");

            entity.ToTable("pagos");

            entity.HasIndex(e => e.FechaPago, "idx_pagos_fecha");

            entity.Property(e => e.IdPago).HasColumnName("id_pago");
            entity.Property(e => e.FechaPago)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_pago");
            entity.Property(e => e.IdPedido).HasColumnName("id_pedido");
            entity.Property(e => e.IdTurnoCaja).HasColumnName("id_turno_caja");
            entity.Property(e => e.IdUsuarioCajero).HasColumnName("id_usuario_cajero");
            entity.Property(e => e.MetodoPago)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("metodo_pago");
            entity.Property(e => e.Monto)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("monto");

            entity.HasOne(d => d.IdPedidoNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdPedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__pagos__id_pedido__40F9A68C");

            entity.HasOne(d => d.IdTurnoCajaNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdTurnoCaja)
                .HasConstraintName("FK__pagos__id_turno___44CA3770");

            entity.HasOne(d => d.IdUsuarioCajeroNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdUsuarioCajero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__pagos__id_usuari__43D61337");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.IdPedido).HasName("PK__pedidos__6FF01489D61E0A4B");

            entity.ToTable("pedidos");

            entity.HasIndex(e => new { e.IdTurno, e.FechaHora }, "idx_pedidos_turno_fecha");

            entity.Property(e => e.IdPedido).HasColumnName("id_pedido");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("abierto")
                .HasColumnName("estado");
            entity.Property(e => e.ClienteNombre)
                .HasMaxLength(150)
                .HasColumnName("cliente_nombre");
            entity.Property(e => e.ClienteIdentificacion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cliente_identificacion");
            entity.Property(e => e.FechaHora)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_hora");
            entity.Property(e => e.IdMesa).HasColumnName("id_mesa");
            entity.Property(e => e.IdMesero).HasColumnName("id_mesero");
            entity.Property(e => e.IdTurno).HasColumnName("id_turno");
            entity.Property(e => e.NumComensales)
                .HasDefaultValue(1)
                .HasColumnName("num_comensales");
            entity.Property(e => e.TipoServicio)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("local")
                .HasColumnName("tipo_servicio");

            entity.HasOne(d => d.IdMesaNavigation).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.IdMesa)
                .HasConstraintName("FK__pedidos__id_mesa__2A164134");

            entity.HasOne(d => d.IdMeseroNavigation).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.IdMesero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__pedidos__id_mese__2B0A656D");

            entity.HasOne(d => d.IdTurnoNavigation).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.IdTurno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__pedidos__id_turn__29221CFB");
        });

        modelBuilder.Entity<Plato>(entity =>
        {
            entity.HasKey(e => e.IdPlato).HasName("PK__platos__04D4F2C0FF85A146");

            entity.ToTable("platos");

            entity.Property(e => e.IdPlato).HasColumnName("id_plato");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.IdCategoriaPlato).HasColumnName("id_categoria_plato");
            entity.Property(e => e.ImagenUrl).HasColumnName("imagen_url");
            entity.Property(e => e.Nombre)
                .HasMaxLength(120)
                .HasColumnName("nombre");
            entity.Property(e => e.PrecioVenta)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("precio_venta");
            entity.Property(e => e.TiempoPreparacionMin).HasColumnName("tiempo_preparacion_min");

            entity.HasOne(d => d.IdCategoriaPlatoNavigation).WithMany(p => p.Platos)
                .HasForeignKey(d => d.IdCategoriaPlato)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__platos__id_categ__1BC821DD");

            entity.HasMany(d => d.IdTurnos).WithMany(p => p.IdPlatos)
                .UsingEntity<Dictionary<string, object>>(
                    "PlatoTurno",
                    r => r.HasOne<Turno>().WithMany()
                        .HasForeignKey("IdTurno")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__plato_tur__id_tu__208CD6FA"),
                    l => l.HasOne<Plato>().WithMany()
                        .HasForeignKey("IdPlato")
                        .HasConstraintName("FK__plato_tur__id_pl__1F98B2C1"),
                    j =>
                    {
                        j.HasKey("IdPlato", "IdTurno").HasName("pk_plato_turno");
                        j.ToTable("plato_turno");
                        j.IndexerProperty<int>("IdPlato").HasColumnName("id_plato");
                        j.IndexerProperty<int>("IdTurno").HasColumnName("id_turno");
                    });
        });

        modelBuilder.Entity<PlatoIngrediente>(entity =>
        {
            entity.HasKey(e => e.IdPlatoIngrediente).HasName("PK__plato_in__05B2944E05C0AF2B");

            entity.ToTable("plato_ingredientes");

            entity.Property(e => e.IdPlatoIngrediente).HasColumnName("id_plato_ingrediente");
            entity.Property(e => e.CantidadRequerida)
                .HasColumnType("numeric(10, 3)")
                .HasColumnName("cantidad_requerida");
            entity.Property(e => e.IdPlato).HasColumnName("id_plato");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.IdUnidadMedida).HasColumnName("id_unidad_medida");

            entity.HasOne(d => d.IdPlatoNavigation).WithMany(p => p.PlatoIngredientes)
                .HasForeignKey(d => d.IdPlato)
                .HasConstraintName("FK__plato_ing__id_pl__236943A5");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.PlatoIngredientes)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__plato_ing__id_pr__245D67DE");

            entity.HasOne(d => d.IdUnidadMedidaNavigation).WithMany(p => p.PlatoIngredientes)
                .HasForeignKey(d => d.IdUnidadMedida)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__plato_ing__id_un__25518C17");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__producto__FF341C0DCAFB692A");

            entity.ToTable("productos");

            entity.HasIndex(e => e.CodigoSku, "UQ__producto__1E3E22FE1CF3EFFD").IsUnique();

            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.CodigoSku)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("codigo_sku");
            entity.Property(e => e.CostoPromedio)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("costo_promedio");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.EsPerecedero)
                .HasDefaultValue(true)
                .HasColumnName("es_perecedero");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.IdCategoriaInsumo).HasColumnName("id_categoria_insumo");
            entity.Property(e => e.IdProveedorPrincipal).HasColumnName("id_proveedor_principal");
            entity.Property(e => e.IdUnidadMedida).HasColumnName("id_unidad_medida");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
            entity.Property(e => e.PuntoReorden)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("punto_reorden");
            entity.Property(e => e.RequiereRefrigeracion).HasColumnName("requiere_refrigeracion");
            entity.Property(e => e.StockMaximo)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("stock_maximo");
            entity.Property(e => e.StockMinimo)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("stock_minimo");
            entity.Property(e => e.VidaUtilDias).HasColumnName("vida_util_dias");

            entity.HasOne(d => d.IdCategoriaInsumoNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdCategoriaInsumo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__productos__id_ca__693CA210");

            entity.HasOne(d => d.IdProveedorPrincipalNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdProveedorPrincipal)
                .HasConstraintName("FK__productos__id_pr__6B24EA82");

            entity.HasOne(d => d.IdUnidadMedidaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdUnidadMedida)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__productos__id_un__6A30C649");
        });

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.IdProveedor).HasName("PK__proveedo__8D3DFE28561482DD");

            entity.ToTable("proveedores");

            entity.HasIndex(e => e.Ruc, "UQ__proveedo__C2B74E614F6BF1E6").IsUnique();

            entity.Property(e => e.IdProveedor).HasColumnName("id_proveedor");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.CondicionesPago)
                .HasMaxLength(100)
                .HasColumnName("condiciones_pago");
            entity.Property(e => e.ContactoNombre)
                .HasMaxLength(100)
                .HasColumnName("contacto_nombre");
            entity.Property(e => e.Direccion).HasColumnName("direccion");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(150)
                .HasColumnName("razon_social");
            entity.Property(e => e.Ruc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ruc");
            entity.Property(e => e.Telefono)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Turno>(entity =>
        {
            entity.HasKey(e => e.IdTurno).HasName("PK__turnos__C68E73971A5419FE");

            entity.ToTable("turnos");

            entity.Property(e => e.IdTurno).HasColumnName("id_turno");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.HoraFin).HasColumnName("hora_fin");
            entity.Property(e => e.HoraInicio).HasColumnName("hora_inicio");
            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<TurnosCaja>(entity =>
        {
            entity.HasKey(e => e.IdTurnoCaja).HasName("PK__turnos_c__8A54E044C762762C");

            entity.ToTable("turnos_caja");

            entity.Property(e => e.IdTurnoCaja).HasColumnName("id_turno_caja");
            entity.Property(e => e.Diferencia)
                .HasComputedColumnSql("([monto_cierre_real]-[monto_cierre_sistema])", true)
                .HasColumnType("numeric(11, 2)")
                .HasColumnName("diferencia");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("abierto")
                .HasColumnName("estado");
            entity.Property(e => e.FechaApertura)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_apertura");
            entity.Property(e => e.FechaCierre).HasColumnName("fecha_cierre");
            entity.Property(e => e.IdUsuarioResponsable).HasColumnName("id_usuario_responsable");
            entity.Property(e => e.MontoApertura)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("monto_apertura");
            entity.Property(e => e.MontoCierreReal)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("monto_cierre_real");
            entity.Property(e => e.MontoCierreSistema)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("monto_cierre_sistema");

            entity.HasOne(d => d.IdUsuarioResponsableNavigation).WithMany(p => p.TurnosCajas)
                .HasForeignKey(d => d.IdUsuarioResponsable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__turnos_ca__id_us__3C34F16F");
        });

        modelBuilder.Entity<UbicacionesAlmacenamiento>(entity =>
        {
            entity.HasKey(e => e.IdUbicacion).HasName("PK__ubicacio__81BAA59134CCF95E");

            entity.ToTable("ubicaciones_almacenamiento");

            entity.Property(e => e.IdUbicacion).HasColumnName("id_ubicacion");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.CapacidadUnidades).HasColumnName("capacidad_unidades");
            entity.Property(e => e.IdResponsable).HasColumnName("id_responsable");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.TemperaturaMaxC)
                .HasColumnType("numeric(4, 1)")
                .HasColumnName("temperatura_max_c");
            entity.Property(e => e.TemperaturaMinC)
                .HasColumnType("numeric(4, 1)")
                .HasColumnName("temperatura_min_c");
            entity.Property(e => e.Tipo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo");

            entity.HasOne(d => d.IdResponsableNavigation).WithMany(p => p.UbicacionesAlmacenamientos)
                .HasForeignKey(d => d.IdResponsable)
                .HasConstraintName("FK__ubicacion__id_re__6477ECF3");
        });

        modelBuilder.Entity<UnidadMedida>(entity =>
        {
            entity.HasKey(e => e.IdUnidad).HasName("PK__unidades__95D7C92B77B445E5");

            entity.ToTable("unidades_medida");

            entity.Property(e => e.IdUnidad).HasColumnName("id_unidad");
            entity.Property(e => e.Abreviatura)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("abreviatura");
            entity.Property(e => e.Nombre)
                .HasMaxLength(40)
                .HasColumnName("nombre");
            entity.Property(e => e.Tipo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__usuarios__4E3E04ADC185682E");

            entity.ToTable("usuarios");

            entity.HasIndex(e => e.UsuarioLogin, "UQ__usuarios__4ADECE1231697024").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__usuarios__AB6E61644525768A").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Cargo)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("cargo");
            entity.Property(e => e.Email)
                .HasMaxLength(120)
                .HasColumnName("email");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(120)
                .HasColumnName("nombre_completo");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("password_hash");
            entity.Property(e => e.UsuarioLogin)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("usuario_login");
        });

        modelBuilder.Entity<VwAlertasStockBajo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_alertas_stock_bajo");

            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
            entity.Property(e => e.PuntoReorden)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("punto_reorden");
            entity.Property(e => e.StockTotal)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("stock_total");
        });

        modelBuilder.Entity<VwCostoPlato>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_costo_plato");

            entity.Property(e => e.CostoIngredientes)
                .HasColumnType("numeric(38, 5)")
                .HasColumnName("costo_ingredientes");
            entity.Property(e => e.IdPlato).HasColumnName("id_plato");
            entity.Property(e => e.MargenEstimado)
                .HasColumnType("numeric(38, 5)")
                .HasColumnName("margen_estimado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(120)
                .HasColumnName("nombre");
            entity.Property(e => e.PrecioVenta)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("precio_venta");
        });

        modelBuilder.Entity<VwEgresosDia>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_egresos_dia");

            entity.Property(e => e.Dia).HasColumnName("dia");
            entity.Property(e => e.Egresos)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("egresos");
        });

        modelBuilder.Entity<VwIngresosDia>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ingresos_dia");

            entity.Property(e => e.Dia).HasColumnName("dia");
            entity.Property(e => e.Ingresos)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("ingresos");
        });

        modelBuilder.Entity<VwResumenFinancieroDiario>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_resumen_financiero_diario");

            entity.Property(e => e.Dia).HasColumnName("dia");
            entity.Property(e => e.Egresos)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("egresos");
            entity.Property(e => e.Ingresos)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("ingresos");
            entity.Property(e => e.UtilidadNeta)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("utilidad_neta");
        });

        modelBuilder.Entity<VwStockProduccion>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_stock_produccion");

            entity.Property(e => e.Insumo)
                .HasMaxLength(150)
                .HasColumnName("insumo");
            entity.Property(e => e.PuntoReorden)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("punto_reorden");
            entity.Property(e => e.StockActual)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("stock_actual");
            entity.Property(e => e.StockMinimo)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("stock_minimo");
            entity.Property(e => e.Ubicacion)
                .HasMaxLength(100)
                .HasColumnName("ubicacion");
        });

        modelBuilder.Entity<VwVentasPorTurno>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ventas_por_turno");

            entity.Property(e => e.CategoriaPlato)
                .HasMaxLength(60)
                .HasColumnName("categoria_plato");
            entity.Property(e => e.Dia).HasColumnName("dia");
            entity.Property(e => e.IngresoGenerado)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("ingreso_generado");
            entity.Property(e => e.Plato)
                .HasMaxLength(120)
                .HasColumnName("plato");
            entity.Property(e => e.Turno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("turno");
            entity.Property(e => e.UnidadesVendidas)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unidades_vendidas");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
