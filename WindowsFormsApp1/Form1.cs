using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.IO;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // ОСНОВНАЯ ИНФОРМАЦИЯ (первая панель)
                string hostname = Dns.GetHostName();
                IPGlobalProperties ipProps = IPGlobalProperties.GetIPGlobalProperties();
                string domainname = ipProps.DomainName;

                if (string.IsNullOrWhiteSpace(domainname))
                {
                    domainname = "Домен не найден (рабочая группа)";
                }

                string fqdn = string.IsNullOrWhiteSpace(ipProps.DomainName) ? hostname : $"{hostname}.{domainname}";

                label2.Text = $"hostname - {hostname}";
                label3.Text = $"Имя домена - {domainname}";
                label4.Text = $"Полное доменное имя - {fqdn}";

                // СЕТЕВЫЕ АДАПТЕРЫ (первая панель - ListView)
                NetworkInterface[] adapters = NetworkInterface.GetAllNetworkInterfaces();
                listView1.Items.Clear();

                foreach (NetworkInterface adapter in adapters)
                {
                    string adaptername = adapter.Name;
                    string adapterdescription = adapter.Description;
                    NetworkInterfaceType adapterNetworkInterfaceType = adapter.NetworkInterfaceType;
                    OperationalStatus adapteroperationstatus = adapter.OperationalStatus;
                    PhysicalAddress mac = adapter.GetPhysicalAddress();
                    byte[] macBytes = mac.GetAddressBytes();

                    string macAddress = BitConverter.ToString(macBytes);
                    string macSize = macBytes.Length > 0 ? $"{macBytes.Length} байт" : "0 байт";

                    if (string.IsNullOrEmpty(macAddress) || macAddress == "00-00-00-00-00-00")
                    {
                        macAddress = "Нет MAC-адреса";
                        macSize = "0 байт";
                    }

                    // Получаем IP-свойства для адаптера
                    IPInterfaceProperties ipProperties = adapter.GetIPProperties();

                    // IPv4 информация
                    string ipv4Address = "Нет IPv4";
                    string ipv4Mask = "Нет маски";
                    string ipv4Size = "0 байт";
                    string ipv4PrefixSize = "0";
                    string defaultGateway = "Нет шлюза";

                    foreach (UnicastIPAddressInformation ip in ipProperties.UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            ipv4Address = ip.Address.ToString();
                            ipv4Mask = ip.IPv4Mask?.ToString() ?? "Нет маски";
                            ipv4Size = "4 байта"; // IPv4 всегда 4 байта
                            ipv4PrefixSize = ip.PrefixLength.ToString();
                            break;
                        }
                    }

                    // Получаем шлюз по умолчанию
                    if (ipProperties.GatewayAddresses.Count > 0)
                    {
                        defaultGateway = ipProperties.GatewayAddresses[0].Address.ToString();
                    }

                    // IPv6 информация
                    string ipv6Info = "Нет IPv6";
                    string ipv6Size = "0 байт";
                    string ipv6PrefixSize = "0";
                    string ipv6Type = "Нет";

                    foreach (UnicastIPAddressInformation ip in ipProperties.UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetworkV6)
                        {
                            ipv6Info = ip.Address.ToString();
                            ipv6Size = "16 байт"; // IPv6 всегда 16 байт
                            ipv6PrefixSize = ip.PrefixLength.ToString();

                            // Определяем тип IPv6 адреса
                            if (ip.Address.IsIPv6LinkLocal)
                            {
                                ipv6Type = "Канальный (Link-Local)";
                            }
                            else if (ip.Address.IsIPv6SiteLocal)
                            {
                                ipv6Type = "Уникальный локальный (Site-Local)";
                            }
                            else if (!ip.Address.IsIPv6LinkLocal && !ip.Address.IsIPv6SiteLocal &&
                                     !ip.Address.Equals(IPAddress.IPv6Loopback))
                            {
                                // Проверка на глобальный адрес (не link-local, не site-local, не loopback)
                                byte[] addressBytes = ip.Address.GetAddressBytes();
                                if ((addressBytes[0] & 0xE0) == 0x20) // Глобальные юникаст адреса начинаются с 2000::/3
                                {
                                    ipv6Type = "Глобальный (Global)";
                                }
                                else
                                {
                                    ipv6Type = "Другой тип";
                                }
                            }
                            else if (ip.Address.Equals(IPAddress.IPv6Loopback))
                            {
                                ipv6Type = "Loopback";
                            }
                            break;
                        }
                    }

                    // Создаем элемент для основного ListView (имя адаптера)
                    ListViewItem item = new ListViewItem(adaptername);
                    item.SubItems.Add(adapterdescription);
                    item.SubItems.Add(adapterNetworkInterfaceType.ToString());
                    item.SubItems.Add(adapteroperationstatus.ToString());
                    item.SubItems.Add(macAddress);
                    listView1.Items.Add(item);

                    // Информация о размере MAC-адреса
                    ListViewItem itemMacInfo = new ListViewItem("");
                    itemMacInfo.SubItems.Add($"  └─ Размер MAC: {macSize}");
                    itemMacInfo.SubItems.Add("");
                    itemMacInfo.SubItems.Add("");
                    itemMacInfo.SubItems.Add("");
                    listView1.Items.Add(itemMacInfo);

                    // IPv4 информация
                    ListViewItem itemIPv4 = new ListViewItem("");
                    itemIPv4.SubItems.Add($"  └─ IPv4: {ipv4Address}");
                    itemIPv4.SubItems.Add("");
                    itemIPv4.SubItems.Add("");
                    itemIPv4.SubItems.Add("");
                    listView1.Items.Add(itemIPv4);

                    // Маска IPv4
                    ListViewItem itemIPv4Mask = new ListViewItem("");
                    itemIPv4Mask.SubItems.Add($"      Маска: {ipv4Mask}");
                    itemIPv4Mask.SubItems.Add("");
                    itemIPv4Mask.SubItems.Add("");
                    itemIPv4Mask.SubItems.Add("");
                    listView1.Items.Add(itemIPv4Mask);

                    // Размер и префикс IPv4
                    ListViewItem itemIPv4Size = new ListViewItem("");
                    itemIPv4Size.SubItems.Add($"      Размер: {ipv4Size}, Префикс: {ipv4PrefixSize}");
                    itemIPv4Size.SubItems.Add("");
                    itemIPv4Size.SubItems.Add("");
                    itemIPv4Size.SubItems.Add("");
                    listView1.Items.Add(itemIPv4Size);

                    // Шлюз по умолчанию
                    ListViewItem itemGateway = new ListViewItem("");
                    itemGateway.SubItems.Add($"  └─ Шлюз по умолчанию: {defaultGateway}");
                    itemGateway.SubItems.Add("");
                    itemGateway.SubItems.Add("");
                    itemGateway.SubItems.Add("");
                    listView1.Items.Add(itemGateway);

                    // IPv6 информация (если есть)
                    if (ipv6Info != "Нет IPv6")
                    {
                        ListViewItem itemIPv6 = new ListViewItem("");
                        itemIPv6.SubItems.Add($"  └─ IPv6: {ipv6Info}");
                        itemIPv6.SubItems.Add("");
                        itemIPv6.SubItems.Add("");
                        itemIPv6.SubItems.Add("");
                        listView1.Items.Add(itemIPv6);

                        ListViewItem itemIPv6Info = new ListViewItem("");
                        itemIPv6Info.SubItems.Add($"      Размер: {ipv6Size}, Префикс: {ipv6PrefixSize}, Тип: {ipv6Type}");
                        itemIPv6Info.SubItems.Add("");
                        itemIPv6Info.SubItems.Add("");
                        itemIPv6Info.SubItems.Add("");
                        listView1.Items.Add(itemIPv6Info);
                    }
                    else
                    {
                        ListViewItem itemIPv6 = new ListViewItem("");
                        itemIPv6.SubItems.Add($"  └─ IPv6: {ipv6Info}");
                        itemIPv6.SubItems.Add("");
                        itemIPv6.SubItems.Add("");
                        itemIPv6.SubItems.Add("");
                        listView1.Items.Add(itemIPv6);
                    }

                    // Разделитель между адаптерами
                    ListViewItem itemSeparator = new ListViewItem("────────────────────");
                    itemSeparator.SubItems.Add("──────────────────────────────────────────────────");
                    itemSeparator.SubItems.Add("──────────────");
                    itemSeparator.SubItems.Add("────────");
                    itemSeparator.SubItems.Add("────────────────────");
                    listView1.Items.Add(itemSeparator);
                }

                if (listView1.Items.Count > 0)
                {
                    listView1.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
                }

                // СПЕЦИАЛЬНЫЕ IP-АДРЕСА (вторая панель)

                // IPv4 специальные адреса
                IPAddress loopbackIPv4 = IPAddress.Loopback;           // 127.0.0.1
                IPAddress broadcastIPv4 = IPAddress.Broadcast;         // 255.255.255.255
                IPAddress anyIPv4 = IPAddress.Any;                     // 0.0.0.0

                // IPv6 специальные адреса
                IPAddress loopbackIPv6 = IPAddress.IPv6Loopback;       // ::1
                IPAddress anyIPv6 = IPAddress.IPv6Any;                 // ::

                // IPv6 multicast адреса
                IPAddress ipv6AllNodesMulticast = IPAddress.Parse("FF01::1");  // все узлы
                IPAddress ipv6AllRoutersMulticast = IPAddress.Parse("FF01::2"); // все роутеры

                // Обновляем label'ы для IPv4
                label9.Text = $"Петля обратной связи - {loopbackIPv4}";
                label10.Text = $"Широковещательный - {broadcastIPv4}";
                label11.Text = $"Все сетевые интерфейсы (Any) - {anyIPv4}";

                // Обновляем label'ы для IPv6 (основные)
                label6.Text = $"Loopback - {loopbackIPv6}";
                label7.Text = $"Петля обратной связи - {loopbackIPv6}";
                label8.Text = $"Все сетевые интерфейсы (Any) - {anyIPv6}";

                // Дополнительная информация о multicast (IPv6)
                label15.Text = $"Multicast (все узлы) - {ipv6AllNodesMulticast}";
                label16.Text = $"Multicast (все роутеры) - {ipv6AllRoutersMulticast}";

                // Пояснение про широковещательный в IPv6
                label7.Text = "Широковещательный - не используется (multicast)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении информации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string dnsName = textBox1.Text.Trim();

                if (string.IsNullOrWhiteSpace(dnsName))
                {
                    MessageBox.Show("Введите DNS имя", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Очищаем предыдущие результаты
                listView2.Items.Clear();

                // Получаем информацию о хосте
                IPHostEntry hostEntry = Dns.GetHostEntry(dnsName);

                // Списки для IPv4 и IPv6 адресов
                List<string> ipv4List = new List<string>();
                List<string> ipv6List = new List<string>();

                // Разделяем адреса по типам
                foreach (IPAddress address in hostEntry.AddressList)
                {
                    if (address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        ipv4List.Add(address.ToString());
                    }
                    else if (address.AddressFamily == AddressFamily.InterNetworkV6)
                    {
                        ipv6List.Add(address.ToString());
                    }
                }

                // Псевдонимы (Aliases)
                if (hostEntry.Aliases != null && hostEntry.Aliases.Length > 0)
                {
                    foreach (string alias in hostEntry.Aliases)
                    {
                        ListViewItem item = new ListViewItem("Псевдоним");
                        item.SubItems.Add(alias);
                        item.SubItems.Add("Дополнительное имя хоста");
                        listView2.Items.Add(item);
                    }
                }
                else
                {
                    ListViewItem item = new ListViewItem("Псевдонимы");
                    item.SubItems.Add("Нет псевдонимов");
                    item.SubItems.Add("Alias-имена отсутствуют");
                    listView2.Items.Add(item);
                }

                // Добавляем в ListView основную информацию
                ListViewItem itemHost = new ListViewItem("Имя хоста");
                itemHost.SubItems.Add(hostEntry.HostName);
                itemHost.SubItems.Add("Каноническое имя");
                listView2.Items.Add(itemHost);

                foreach (string ipv4 in ipv4List)
                {
                    ListViewItem itemIPv4 = new ListViewItem("IPv4 адрес");
                    itemIPv4.SubItems.Add(ipv4);
                    itemIPv4.SubItems.Add("Адрес IPv4");
                    listView2.Items.Add(itemIPv4);
                }

                foreach (string ipv6 in ipv6List)
                {
                    ListViewItem itemIPv6 = new ListViewItem("IPv6 адрес");
                    itemIPv6.SubItems.Add(ipv6);
                    itemIPv6.SubItems.Add("Адрес IPv6");
                    listView2.Items.Add(itemIPv6);
                }

                // Автоматически подгоняем ширину колонок
                listView2.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            }
            catch (System.Net.Sockets.SocketException)
            {
                MessageBox.Show($"Не удалось найти DNS имя: {textBox1.Text}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string computer = textBox2.Text.Trim();
                string share = textBox3.Text.Trim();
                string filename = textBox4.Text.Trim();

                if (string.IsNullOrWhiteSpace(computer) || string.IsNullOrWhiteSpace(share))
                {
                    MessageBox.Show("Заполните поля компьютер и папка", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Формируем UNC путь
                string uncPath = $@"\\{computer}\{share}";

                // Проверяем существование пути
                bool pathExists = Directory.Exists(uncPath);

                ListViewItem item = new ListViewItem("Проверка пути");
                item.SubItems.Add(uncPath);
                item.SubItems.Add(pathExists ? "Доступен" : "Недоступен");
                listView3.Items.Add(item);

                if (pathExists)
                {
                    // Показываем содержимое папки
                    try
                    {
                        string[] files = Directory.GetFiles(uncPath);
                        string[] directories = Directory.GetDirectories(uncPath);

                        ListViewItem itemFiles = new ListViewItem("Содержимое");
                        itemFiles.SubItems.Add($"Найдено {files.Length} файлов, {directories.Length} папок");
                        itemFiles.SubItems.Add("OK");
                        listView3.Items.Add(itemFiles);
                    }
                    catch (Exception ex)
                    {
                        ListViewItem itemError = new ListViewItem("Ошибка");
                        itemError.SubItems.Add("Не удалось получить содержимое");
                        itemError.SubItems.Add(ex.Message);
                        listView3.Items.Add(itemError);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string computer = textBox2.Text.Trim();
                string share = textBox3.Text.Trim();
                string filename = textBox4.Text.Trim();
                string surname = textBox5.Text.Trim();

                if (string.IsNullOrWhiteSpace(computer) || string.IsNullOrWhiteSpace(share) ||
                    string.IsNullOrWhiteSpace(filename) || string.IsNullOrWhiteSpace(surname))
                {
                    MessageBox.Show("Заполните все поля", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Формируем полный UNC путь к файлу
                string uncFilePath = $@"\\{computer}\{share}\{filename}";

                // Формируем содержимое файла
                string groupNumber = "Группа: 10701224"; // Можно добавить поле для группы
                string content = $"Фамилия: {surname}\n{groupNumber}\nДата создания: {DateTime.Now}";

                // Записываем в файл
                File.WriteAllText(uncFilePath, content, Encoding.UTF8);

                ListViewItem item = new ListViewItem("Создание файла");
                item.SubItems.Add(uncFilePath);
                item.SubItems.Add("Успешно создан");
                listView3.Items.Add(item);

                // Проверяем, что файл создан
                if (File.Exists(uncFilePath))
                {
                    FileInfo fileInfo = new FileInfo(uncFilePath);
                    ListViewItem itemInfo = new ListViewItem("Информация");
                    itemInfo.SubItems.Add($"Размер: {fileInfo.Length} байт");
                    itemInfo.SubItems.Add($"Создан: {fileInfo.CreationTime}");
                    listView3.Items.Add(itemInfo);
                }
            }
            catch (UnauthorizedAccessException)
            {
                ListViewItem item = new ListViewItem("Ошибка");
                item.SubItems.Add("Нет прав доступа");
                item.SubItems.Add("Требуются права на запись");
                listView3.Items.Add(item);
            }
            catch (Exception ex)
            {
                ListViewItem item = new ListViewItem("Ошибка");
                item.SubItems.Add("Исключение");
                item.SubItems.Add(ex.Message);
                listView3.Items.Add(item);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                string computer = textBox2.Text.Trim();
                string share = textBox3.Text.Trim();
                string filename = textBox4.Text.Trim();

                if (string.IsNullOrWhiteSpace(computer) || string.IsNullOrWhiteSpace(share) ||
                    string.IsNullOrWhiteSpace(filename))
                {
                    MessageBox.Show("Заполните поля компьютер, папка и имя файла", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Формируем полный UNC путь к файлу
                string uncFilePath = $@"\\{computer}\{share}\{filename}";

                // Проверяем существование файла
                if (File.Exists(uncFilePath))
                {
                    // Читаем содержимое
                    string content = File.ReadAllText(uncFilePath, Encoding.UTF8);

                    ListViewItem item = new ListViewItem("Чтение файла");
                    item.SubItems.Add(uncFilePath);
                    item.SubItems.Add("Успешно прочитан");
                    listView3.Items.Add(item);

                    // Показываем содержимое
                    string[] lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                    foreach (string line in lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            ListViewItem itemLine = new ListViewItem("Содержимое");
                            itemLine.SubItems.Add(line);
                            itemLine.SubItems.Add("строка");
                            listView3.Items.Add(itemLine);
                        }
                    }
                }
                else
                {
                    ListViewItem item = new ListViewItem("Ошибка");
                    item.SubItems.Add(uncFilePath);
                    item.SubItems.Add("Файл не найден");
                    listView3.Items.Add(item);
                }
            }
            catch (UnauthorizedAccessException)
            {
                ListViewItem item = new ListViewItem("Ошибка");
                item.SubItems.Add("Нет прав доступа");
                item.SubItems.Add("Требуются права на чтение");
                listView3.Items.Add(item);
            }
            catch (Exception ex)
            {
                ListViewItem item = new ListViewItem("Ошибка");
                item.SubItems.Add("Исключение");
                item.SubItems.Add(ex.Message);
                listView3.Items.Add(item);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            listView3.Items.Clear();
        }
    }
}