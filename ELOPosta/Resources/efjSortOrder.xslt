<?xml version="1.0" encoding="windows-1250"?>
<xsl:stylesheet version="2.0" 
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:xs="http://www.w3.org/2001/XMLSchema"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" 
    exclude-result-prefixes="msxsl">
    <xsl:output method="xml" version="1.0" encoding="windows-1250" indent="yes"/>

  <xsl:template match="node()|@*">
     <xsl:choose>
       <xsl:when test="node() = 'kozonseges_tetelek'" >
         <xsl:apply-templates select="kozonseges_tetelek" />
       </xsl:when>
       <xsl:when test="node() = 'nyilvantartott_tetelek'" >
         <xsl:apply-templates select="nyilvantartott_tetelek" />
       </xsl:when>
       <xsl:otherwise>
         <xsl:copy>
           <xsl:apply-templates select="node()|@*"/>
         </xsl:copy>
       </xsl:otherwise>
     </xsl:choose>
  </xsl:template>

  <xsl:template match="kozonseges_tetelek">
	<kozonseges_tetelek>
		<xsl:for-each select="kozonseges_tetel">
		  <xsl:sort select="Gr_Order/text()" data-type="number"/>
		  <xsl:copy-of select="." />
		</xsl:for-each>
		<xsl:for-each select="kozonseges_azon_tetel">
		  <xsl:sort select="Gr_Order/text()" data-type="number"/>
		  <xsl:copy-of select="." />
		</xsl:for-each>
	</kozonseges_tetelek>
  </xsl:template>

  <xsl:template match="nyilvantartott_tetelek">
	<nyilvantartott_tetelek>
		<xsl:for-each select="nyilvantartott_tetel">
		  <xsl:sort select="string-length(substring-before($ragszam_sorrend2, concat('|', @result, '|')))" data-type="number"/>
		  <xsl:sort select="azonosito/text()" data-type="text"/>
		  <xsl:copy-of select="." />
		</xsl:for-each>
	</nyilvantartott_tetelek>
  </xsl:template>

  <xsl:variable name="ragszam_sorrend2" select="'|KA|EL|VV|RB|RL|RU|KR|RR|'"></xsl:variable>
  <xsl:variable name="ragszam_sorrend">
    <xsl:choose>
      <xsl:when test="starts-with(text(), 'KA')">
        <xsl:text>05</xsl:text>
      </xsl:when>
      <xsl:when test="starts-with(text(), 'EL')">
        <xsl:text>10</xsl:text>
      </xsl:when>
      <xsl:when test="starts-with(text(), 'VV')">
        <xsl:text>20</xsl:text>
      </xsl:when>
      <xsl:when test="starts-with(text(), 'RB')">
        <xsl:text>30</xsl:text>
      </xsl:when>
      <xsl:when test="starts-with(text(), 'RL')">
        <xsl:text>40</xsl:text>
      </xsl:when>
      <xsl:when test="starts-with(text(), 'RU')">
        <xsl:text>50</xsl:text>
      </xsl:when>
      <xsl:when test="starts-with(text(), 'KR')">
        <xsl:text>60</xsl:text>
      </xsl:when>
      <xsl:when test="starts-with(text(), 'RR')">
        <xsl:text>70</xsl:text>
      </xsl:when>
    </xsl:choose>
  </xsl:variable>
</xsl:stylesheet>
