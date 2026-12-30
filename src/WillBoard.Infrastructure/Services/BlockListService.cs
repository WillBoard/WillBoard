using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using WillBoard.Core.Classes;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Utilities;

namespace WillBoard.Infrastructure.Services
{
    public class BlockListService : IBlockListService
    {
        private readonly ILogger _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public BlockListService(ILogger<BlockListService> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<bool> CheckDnsBlockListIpVersion4Async(UInt32 ipNumber, IEnumerable<BlockList> blockListCollection)
        {
            var ipAddress = IpConversionUtility.IpVersion4NumberToIpVersion4AddressString(ipNumber);

            var octetCollection = ipAddress.Split('.').Reverse();
            var dnsIp = string.Join(".", octetCollection);

            foreach (var blockList in blockListCollection)
            {
                try
                {
                    var hostAddressCollection = await Dns.GetHostAddressesAsync($"{dnsIp}.{blockList.Address}");
                    if (hostAddressCollection is not null)
                    {
                        foreach (var response in blockList.ResponseCollection)
                        {
                            if (hostAddressCollection.Any(ipa => ipa.ToString() == response) == true)
                            {
                                return true;
                            }
                        }
                    }
                }
                catch (Exception exception)
                {
                    _logger.LogWarning(exception, "Exception occurred during {0} method with IP address {1} and host name {2}.", nameof(CheckDnsBlockListIpVersion4Async), ipAddress.ToString(), $"{dnsIp}.{blockList.Address}");
                }
            }

            return false;
        }

        public async Task<bool> CheckDnsBlockListIpVersion6Async(UInt128 ipNumber, IEnumerable<BlockList> blockListCollection)
        {
            var ipAddress = IpConversionUtility.IpVersion6NumberToIpVersion6AddressString(ipNumber, false);

            var charCollection = ipAddress.Replace(":", "").ToCharArray().Reverse();
            var dnsIp = string.Join(".", charCollection);

            foreach (var blockList in blockListCollection)
            {
                try
                {
                    var hostAddressCollection = await Dns.GetHostAddressesAsync($"{dnsIp}.{blockList.Address}");
                    if (hostAddressCollection is not null)
                    {
                        foreach (var response in blockList.ResponseCollection)
                        {
                            if (hostAddressCollection.Any(ipa => ipa.ToString() == response) == true)
                            {
                                return true;
                            }
                        }
                    }
                }
                catch (Exception exception)
                {
                    _logger.LogWarning(exception, "Exception occurred during {0} method with IP address {1} and host name {2}.", nameof(CheckDnsBlockListIpVersion6Async), ipAddress, $"{dnsIp}.{blockList.Address}");
                }
            }

            return false;
        }

        public async Task<bool> CheckApiBlockListIpVersion4Async(UInt32 ipNumber, IEnumerable<BlockList> blockListCollection)
        {
            var ipAddress = IpConversionUtility.IpVersion4NumberToIpVersion4AddressString(ipNumber);

            foreach (var blockList in blockListCollection)
            {
                try
                {
                    var request = new HttpRequestMessage(HttpMethod.Get, string.Format(blockList.Address, ipAddress));
                    var client = _httpClientFactory.CreateClient();
                    client.Timeout = TimeSpan.FromSeconds(2.5);

                    var response = await client.SendAsync(request);

                    if (response.IsSuccessStatusCode == true)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (blockList.ResponseCollection.Any(r => r == content) == true)
                        {
                            return true;
                        }
                    }
                }
                catch (Exception exception)
                {
                    _logger.LogWarning(exception, "Exception occurred during {0} method with IP address {1}.", nameof(CheckApiBlockListIpVersion4Async), ipAddress);
                }
            }

            return false;
        }

        public async Task<bool> CheckApiBlockListIpVersion6Async(UInt128 ipNumber, IEnumerable<BlockList> blockListCollection)
        {
            var ipAddress = IpConversionUtility.IpVersion6NumberToIpVersion6AddressString(ipNumber, false);

            foreach (var blockList in blockListCollection)
            {
                try
                {
                    var request = new HttpRequestMessage(HttpMethod.Get, string.Format(blockList.Address, ipAddress));
                    var client = _httpClientFactory.CreateClient();
                    client.Timeout = TimeSpan.FromSeconds(2.5);

                    var response = await client.SendAsync(request);

                    if (response.IsSuccessStatusCode == true)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (blockList.ResponseCollection.Any(r => r == content) == true)
                        {
                            return true;
                        }
                    }
                }
                catch (Exception exception)
                {
                    _logger.LogWarning(exception, "Exception occurred during {0} method with IP address {1}.", nameof(CheckApiBlockListIpVersion6Async), ipAddress);
                }
            }

            return false;
        }
    }
}
