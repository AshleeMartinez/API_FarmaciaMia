
using FarmaciaMia_.Controllers;
using FarmaciaMia_.Models.DTO;


namespace FarmaciaMia_.Views
{
    public partial class ClienteForm : Form
    {
        private readonly ApiClient _apiClient;

        public ClienteForm(ApiClient apiClient)
        {
            InitializeComponent();
            _apiClient = apiClient;
        }

        private async void ClienteForm_Load(object sender, EventArgs e)
        {
            await LoadClientesAsync();
        }

        private async Task LoadClientesAsync()
        {
            try
            {
                var clientes = await _apiClient.Clientes.GetAllAsync();
                dgvClientes.DataSource = clientes.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar clientes: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void btnAgregar_Click(object sender, EventArgs e)
        {
            var newCliente = new ClienteCreateDTO
            {
                Nombre = txtNombre.Text,
                Direccion = txtDireccion.Text,
                Correo = txtCorreo.Text,
                Telefono = txtTelefono.Text
            };
            try
            {

                var sucess = await _apiClient.Clientes.CreateAsync(newCliente);
                MessageBox.Show("¡Cliente agregado exitosamente!",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                await LoadClientesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar cliente: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearInputFields()
        {
            txtNombre.Clear();
            txtDireccion.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var cliente = (ClienteDTO)dgvClientes.Rows[e.RowIndex].DataBoundItem;
                txtNombre.Text = cliente.Nombre;
                txtDireccion.Text = cliente.Direccion;
                txtCorreo.Text = cliente.Correo;
                txtTelefono.Text = cliente.Telefono;
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                var selectedCliente = (ClienteDTO)dgvClientes.SelectedRows[0].DataBoundItem;
                var updatedCliente = new ClienteUpdateDTO
                {
                    IdCliente = selectedCliente.IdCliente,
                    Nombre = txtNombre.Text,
                    Direccion = txtDireccion.Text,
                    Correo = txtCorreo.Text,
                    Telefono = txtTelefono.Text
                };

                try
                {
                    var success =
                                await _apiClient.Clientes.UpdateAsync(selectedCliente.IdCliente, updatedCliente);

                    if (success)
                    {
                        MessageBox.Show("¡Cliente actualizado exitosamente!",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputFields();
                        await LoadClientesAsync();
                    }
                    else
                    {
                        MessageBox.Show($"Error al actualizar cliente.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al actualizar cliente: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                MessageBox.Show("Seleccione un cliente para actualizar.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                var selectedCliente = (ClienteDTO)dgvClientes.SelectedRows[0].DataBoundItem;
                var result = MessageBox.Show($"¿Está seguro de que desea eliminar el " +
                    $"cliente '{selectedCliente.IdCliente}'?", "Confirmación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var sucess =
                            await _apiClient.Clientes.DeleteAsync(selectedCliente.IdCliente);

                        if (sucess)
                        {
                            MessageBox.Show("¡Cliente eliminado exitosamente!", "¡Éxito!",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadClientesAsync();
                        }
                        else
                        {
                            MessageBox.Show($"Error al eliminar cliente.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar cliente: {ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un estudiante para eliminar.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}